FROM mcr.microsoft.com/dotnet/aspnet:8.0-windowsservercore-ltsc2022 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443
USER ContainerAdministrator
ADD https://aka.ms/vs/17/release/vc_redist.x64.exe /vc_redist.x64.exe
RUN cmd /c "start /wait C:\vc_redist.x64.exe /quiet /install"

ARG DD_VERSION
ENV DD_VERSION=${DD_VERSION}
ARG DD_GIT_REPOSITORY_URL
ARG DD_GIT_COMMIT_SHA
ENV DD_GIT_REPOSITORY_URL=${DD_GIT_REPOSITORY_URL} 
ENV DD_GIT_COMMIT_SHA=${DD_GIT_COMMIT_SHA}

FROM mcr.microsoft.com/dotnet/sdk:8.0-windowsservercore-ltsc2022 AS build
WORKDIR /src
COPY ["Blueberry.Prism.Api/Blueberry.Prism.Api.csproj", "Blueberry.Prism.Api/"]
COPY ["Blueberry.Prism.Data/Blueberry.Prism.Data.csproj", "Blueberry.Prism.Data/"]
RUN dotnet restore "Blueberry.Prism.Api/Blueberry.Prism.Api.csproj"
COPY . .
WORKDIR "/src/Blueberry.Prism.Api"
RUN dotnet build "Blueberry.Prism.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Blueberry.Prism.Api.csproj" -c Release -o /app/publish

FROM base AS final

ENV DD_TRACER_VERSION=3.6.1

ENV ASPNETCORE_URLS=http://*.80

ENV CORECLR_ENABLE_PROFILING=1
ENV CORECLR_PROFILER={846F5F1C-F9AE-4B07-969E-05C26BC060D8}

SHELL ["powershell", "-Command", "$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue';"]

RUN Write-Host "Downloading Datadog .NET Tracer v$env:DD_TRACER_VERSION" ;\
    (New-Object System.Net.WebClient).DownloadFile('https://github.com/DataDog/dd-trace-dotnet/releases/download/v' + $env:DD_TRACER_VERSION + '/datadog-dotnet-apm-' + $env:DD_TRACER_VERSION + '-x64.msi', 'datadog-apm.msi') ;\
    Write-Host 'Installing Datadog .NET Tracer' ;\
    Start-Process -Wait msiexec -ArgumentList '/i datadog-apm.msi /quiet /qn /norestart /log datadog-apm-msi-installer.log' ;\
    Write-Host 'Datadog .NET Tracer installed, removing installer file' ;\
    Remove-Item 'datadog-apm.msi';
    
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Blueberry.Prism.Api.dll"]
