using NUnit.Framework;
using DoJoin.Services.Extend.Api;
using DoJoin.Services.Extend.Models.Core;
using System.Net;
using System.Net.Http.Headers;
using DoJoin.Core.Configuration;
using DoJoin.Services.Extend.Models.Core.Activity;

namespace DoJoin.Tests.DoJoin.Services.Tests.Extend.Helpers;

[TestFixture]
public class ApiHelperServiceTest : ServiceTest
{
    private string baseUri;
    public IApiHelper _apiHelper;
    public AppSettings _appSettings;
    [OneTimeSetUp]
    public void SetUp()
    {
        _apiHelper = GetService<IApiHelper>();
        _appSettings = GetService<AppSettings>();
        baseUri = _appSettings.Get<ApiConfig>().BaseUriCore;

    }

    #region Home
    [Test]
    public async Task ShouldHomeSectionModelResponseNotBeNull()
    {
        var response = await _apiHelper.RestSharpAsync<List<HomeSectionAM>>(baseUri, "/Home", HttpMethod.Get);
        //http request
        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(200, Is.EqualTo(response.Status));
        });
    }
    [Test]
    public async Task ShouldContentCategoryModelResponseNotBeNull()
    {
        var response = await _apiHelper.RestSharpAsync<List<CategoryAM>>(baseUri, "/Home/Categories", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(200, Is.EqualTo(response.Status));

        });


    }
    [Test]
    public async Task ShouldContentAppSettingsModelResponseNotBeNull()
    {
        var response = await _apiHelper.RestSharpAsync<AppSettingAM>(baseUri, "/Home/AppSettings", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(200, Is.EqualTo(response.Status));
        });


    }
    [Test]
    public async Task ShouldContentCollectionsModelResponseNotBeNull()
    {
        var response = await _apiHelper.RestSharpAsync<List<HomeCollectionAM>>(baseUri, "/Home/Collections", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(200, Is.EqualTo(response.Status));
        });


    }
    [Test]
    public async Task ShouldPopUpModelResponseNotBeNull()
    {
        var response = await _apiHelper.RestSharpAsync<PopUpAM>(baseUri, "/Home/PopUp", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(200, Is.EqualTo(response.Status));
        });
    }

    #endregion

    #region Activity

    [Test]
    [TestCase(2)]
    public async Task ShouldActivityResponseNotBeNull(int id)
    {
        var response = await _apiHelper.RestSharpAsync<ActivityAM>(baseUri, $"/Activities/{id}", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Success);
        });
    }
    [Test]
    [TestCase("%43fwwdt??")]
    public async Task ShouldActivityResponseNotBeNull(string badrequest)
    {
        var response = await _apiHelper.RestSharpAsync<ActivityAM>(baseUri, $"/Activities/{badrequest}", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Success);
        });
    }
    [Test]
    [TestCase("%43fwwdt??")]
    public async Task ShouldActivityfaildNotBeNull(string badrequest)
    {
        var response = await _apiHelper.RestSharpAsync<ActivityAM>(baseUri, $"/Activi/{badrequest}", HttpMethod.Get);

        Assert.Multiple(() =>
        {
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Success);
        });
    }

    #endregion

    [Test]
    public async Task ShouldHomeApiStatusCodeReturnSuccess()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri(baseUri);
        var result = await client.SendAsync(new HttpRequestMessage(HttpMethod.Get, "/Home"));
        result.EnsureSuccessStatusCode();
        Assert.That(HttpStatusCode.OK, Is.EqualTo(result.StatusCode));

    }

    [Test]
    public async Task TestApiWithTimeOut()
    {
        var client = new HttpClient();
        client.BaseAddress = new Uri(baseUri);
        client.Timeout = TimeSpan.FromSeconds(60);

        var httpRequest = new HttpRequestMessage()
        {
            RequestUri = new Uri("/Home", UriKind.Relative),
            Method = HttpMethod.Get,
        };
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        var response = await client.SendAsync(httpRequest);

        Assert.That(HttpStatusCode.OK, Is.EqualTo(response.StatusCode));

    }
}




