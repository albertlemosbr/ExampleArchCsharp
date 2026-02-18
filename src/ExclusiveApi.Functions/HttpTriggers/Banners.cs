using ExclusiveApi.Application.Common;
using ExclusiveApi.Application.DTOs;
using ExclusiveApi.Application.UseCases.Banners;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;

namespace ExclusiveApi.Functions.HttpTriggers;

public class Banners
{
    private readonly GetBannersUseCase _useCase;

    public Banners(GetBannersUseCase useCase)
    {
        _useCase = useCase;
    }

    [Function("GetBanners")]
    [OpenApiOperation(operationId: "get-banners", tags: new[] { "banners" })]

    [OpenApiParameter(name: "pageNumber", In = ParameterLocation.Query,
        Required = false, Type = typeof(int), Description = "Número da página")]

    [OpenApiParameter(name: "pageSize", In = ParameterLocation.Query,
        Required = false, Type = typeof(int), Description = "Tamanho da página")]

    [OpenApiParameter(name: "startDate", In = ParameterLocation.Query,
        Required = false, Type = typeof(string), Description = "Data início (yyyy-MM-dd)")]

    [OpenApiParameter(name: "endDate", In = ParameterLocation.Query,
        Required = false, Type = typeof(string), Description = "Data fim (yyyy-MM-dd)")]

    [OpenApiResponseWithBody(
        statusCode: HttpStatusCode.OK,
        contentType: "application/json",
        bodyType: typeof(PagedResult<BannerDTO>),
        Description = "Retorna lista de banners.")]
    public async Task<HttpResponseData> GetBanners(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "banners")]
        HttpRequestData req)
    {
        try
        {
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);

            int pageNumber = int.TryParse(query["pageNumber"], out var p) ? p : 1;
            int pageSize = int.TryParse(query["pageSize"], out var s) ? s : 10;

            string? startDate = query["startDate"];
            string? endDate = query["endDate"];

            var result = await _useCase.Execute(
                pageNumber,
                pageSize,
                startDate,
                endDate);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync(ex.Message);
            return response;
        }
    }
}
