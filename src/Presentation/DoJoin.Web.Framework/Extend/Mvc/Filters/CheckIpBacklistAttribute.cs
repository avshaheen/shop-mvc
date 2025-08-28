using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using DoJoin.Core;
using DoJoin.Core.Domain.Security;
using DoJoin.Data;
using DoJoin.Services.Logging;
using System.Net;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using DoJoin.Core.Domain.Common;
using System.Collections;
using System.Net.Sockets;

namespace DoJoin.Web.Framework.Mvc.Filters;

/// <summary>
/// Represents filter attribute that validates IP address
/// </summary>
public sealed class CheckIpBacklistAttribute : TypeFilterAttribute
{
    #region Ctor

    /// <summary>
    /// Create instance of the filter attribute
    /// </summary>
    public CheckIpBacklistAttribute() : base(typeof(CheckIpBacklistFilter))
    {
    }

    #endregion

    #region Nested filter

    /// <summary>
    /// Represents a filter that validates IP address
    /// </summary>
    private class CheckIpBacklistFilter : IAsyncActionFilter
    {
        #region Fields

        protected readonly IWebHelper _webHelper;
        protected readonly SecuritySettings _securitySettings;
        protected readonly ILogger _logger;

        #endregion

        #region Ctor

        public CheckIpBacklistFilter(IWebHelper webHelper,
            SecuritySettings securitySettings,
            ILogger logger)
        {
            _webHelper = webHelper;
            _securitySettings = securitySettings;
            _logger = logger;
        }

        #endregion

        #region Utilities
        /// Returns TRUE if the given IP address is contained in the given subnetmask, FALSE otherwise.
        /// Examples:
        /// - IsInSubnet("192.168.5.1", "192.168.5.85/24") -> TRUE
        /// - IsInSubnet("192.168.5.1", "192.168.5.85/32") -> FALSE
        /// ref.: https://stackoverflow.com/a/56461160
        /// </summary>
        /// <param name="address">The IP Address to check</param>
        /// <param name="subnetMask">The SubnetMask</param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public  bool IsInSubnetMask(string ipAddress, string subnetMask)
        {
            var address = IPAddress.Parse(ipAddress);
            var slashIdx = subnetMask.IndexOf("/");
            if (slashIdx == -1)
            {
                // We only handle netmasks in format "IP/PrefixLength".
                // throw new NotSupportedException("Only SubNetMasks with a given prefix length are supported.");
                _logger.Warning($"On ip Black list 'Only SubNetMasks with a given prefix length are supported.' Address :{ipAddress} subnetMask: {subnetMask}");
                return false;
            }
            // First parse the address of the netmask before the prefix length.
            var maskAddress = IPAddress.Parse(subnetMask.Substring(0, slashIdx));

            if (maskAddress.AddressFamily != address.AddressFamily)
            {
                // We got something like an IPV4-Address for an IPv6-Mask. This is not valid.
                _logger.Warning($"On ip Black list 'We got something like an IPV4-Address for an IPv6-Mask. This is not valid.' Address :{ipAddress} subnetMask: {subnetMask}");
                return false;
            }

            // Now find out how long the prefix is.
            int maskLength = int.Parse(subnetMask.Substring(slashIdx + 1));

            if (maskLength == 0)
                return true;

            if (maskLength < 0)
            {
                //throw new NotSupportedException("A Subnetmask should not be less than 0.");
                _logger.Warning($"On ip Black list 'A Subnetmask should not be less than 0.' Address :{ipAddress} subnetMask: {subnetMask}");

                return false;
            }

            if (maskAddress.AddressFamily == AddressFamily.InterNetwork)
            {
                var maskAddressBits = BitConverter.ToUInt32(maskAddress.GetAddressBytes().Reverse().ToArray(), 0);
                var ipAddressBits = BitConverter.ToUInt32(address.GetAddressBytes().Reverse().ToArray(), 0);
                uint mask = uint.MaxValue << (32 - maskLength);

                // https://stackoverflow.com/a/1499284/3085985
                // Bitwise AND mask and MaskAddress, this should be the same as mask and IpAddress
                // as the end of the mask is 0000 which leads to both addresses to end with 0000
                // and to start with the prefix.
                return (maskAddressBits & mask) == (ipAddressBits & mask);
            }

            if (maskAddress.AddressFamily == AddressFamily.InterNetworkV6)
            {
                // Convert the mask address to a BitArray. Reverse the BitArray to compare the bits of each byte in the right order.
                var maskAddressBits = new BitArray(maskAddress.GetAddressBytes().Reverse().ToArray());

                // And convert the IpAddress to a BitArray. Reverse the BitArray to compare the bits of each byte in the right order.
                var ipAddressBits = new BitArray(address.GetAddressBytes().Reverse().ToArray());
                var ipAddressLength = ipAddressBits.Length;

                if (maskAddressBits.Length != ipAddressBits.Length)
                {
                    _logger.Warning($"On ip Balck list 'Length of IP Address and Subnet Mask do not match.' Address :{ipAddress} subnetMask: {subnetMask}");
                    return false;
                    //throw new ArgumentException("Length of IP Address and Subnet Mask do not match.");
                }

                // Compare the prefix bits.
                for (var i = ipAddressLength - 1; i >= ipAddressLength - maskLength; i--)
                    if (ipAddressBits[i] != maskAddressBits[i])
                        return false;

                return true;
            }

            return false;
        }
        /// <summary>
        /// Called asynchronously before the action, after model binding is complete.
        /// </summary>
        /// <param name="context">A context for action filters</param>
        private void ValidateIpAddress(ActionExecutingContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.HttpContext.Request == null)
                return;

            if (!DataSettingsManager.IsDatabaseInstalled())
                return;

            //get action and controller names
            var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            var actionName = actionDescriptor?.ActionName;
            var controllerName = actionDescriptor?.ControllerName;

            if (string.IsNullOrEmpty(actionName) || string.IsNullOrEmpty(controllerName))
                return;

            //don't validate on the 'Access denied' page
            if (controllerName.Equals("Profile", StringComparison.InvariantCultureIgnoreCase) &&
                actionName.Equals("AccessDenied", StringComparison.InvariantCultureIgnoreCase))
            {
                return;
            }

            //get allowed IP addresses
            var ipAddresses = _securitySettings.IpBlackList;

            //there are no restrictions
            if (ipAddresses == null || !ipAddresses.Any())
                return;

            //whether current IP is allowed
            var currentIp = _webHelper.GetCurrentIpAddress();
            bool isBlackList = false;
            string reasonBlackList = "";

            foreach (var ip in ipAddresses)
            {
                char[] MyChar = { ' ', '\t','\r','\n'};

                var ipAddress = ip.Trim(MyChar);
                    ipAddress = ipAddress.Replace(" ","");

                if (ipAddress.Length == 0)
                    continue;

                if (ipAddress.Contains("/"))
                {
                    try
                    {
                        if ((IsInSubnetMask(currentIp, ipAddress)))
                        {
                            isBlackList = true;
                            reasonBlackList = ipAddress;
                            continue;
                        }
                    }
                    catch (Exception ex) {
                        _logger.Warning($"Exception on ip black List checker , user-Ip :{currentIp} BlackList: {ipAddress}", ex);
                    }
             
                }
                else
                {
                    if (ipAddress.Equals(currentIp, StringComparison.InvariantCultureIgnoreCase))
                     {
                        isBlackList = true;
                        reasonBlackList = ipAddress;
                        continue;
                    }   
                }
            }

            if (!isBlackList)
                return;

            _logger.Warning($"AccessDenied Response for BlackList Ip user-Ip :{currentIp} BlackList: {reasonBlackList}");

            //redirect to 'Access denied' page
            context.Result = new RedirectToActionResult("AccessDenied", "Profile",null);
        }

        #endregion

            #region Methods

            /// <summary>
            /// Called asynchronously before the action, after model binding is complete.
            /// </summary>
            /// <param name="context">A context for action filters</param>
            /// <param name="next">A delegate invoked to execute the next action filter or the action itself</param>
            /// <returns>A task that represents the asynchronous operation</returns>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            ValidateIpAddress(context);
            if (context.Result == null)
                await next();
        }

        #endregion
    }

    #endregion
}





