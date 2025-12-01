#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["SomeCompany.Interview.EmployeeService.Api/SomeCompany.Interview.EmployeeService.Api.csproj", "SomeCompany.Interview.EmployeeService.Api/"]
RUN dotnet restore "SomeCompany.Interview.EmployeeService/SomeCompany.Interview.EmployeeService.csproj"
COPY . .
WORKDIR "/src/SomeCompany.Interview.EmployeeService"
RUN dotnet build "SomeCompany.Interview.EmployeeService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SomeCompany.Interview.EmployeeService.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SomeCompany.Interview.EmployeeService.Api.dll"]