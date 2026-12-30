# =============================================================================
#  The test-runner image. It's Microsoft's official Playwright image (Ubuntu 24.04
#  "noble", Chromium + every system library it needs) with our tests built into it.
#
#  ⚠ The image tag (v1.66.1) MUST match the Microsoft.Playwright.NUnit version in
#  GiteaTests.csproj: each Playwright release expects one exact browser build.
#
#  Built and run by:  ./scripts/run-tests-docker.sh   (service "tests" in docker-compose.yml)
# =============================================================================
FROM mcr.microsoft.com/playwright/dotnet:v1.66.1-noble

ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1 \
    # The container runs as YOUR user id (see compose), which has no home folder here.
    HOME=/tmp \
    DOTNET_CLI_HOME=/tmp

WORKDIR /src

# 1) Restore packages first, in their own layer: Docker re-uses it until the .csproj changes,
#    so editing a test doesn't re-download anything (the same trick as copying pom.xml first).
ENV NUGET_PACKAGES=/opt/nuget-packages
# [[N29]]
COPY GiteaTests/GiteaTests.csproj GiteaTests/
RUN dotnet restore GiteaTests/GiteaTests.csproj

# 2) Then the code, compiled once at image build time (warnings are errors, see the csproj).
COPY GiteaTests/ GiteaTests/
RUN dotnet build GiteaTests -c Release --no-restore && chmod -R a+rX /src /opt/nuget-packages

# 3) What the container does when it starts: run the tests, write reports to /reports/<RUN_ID>.
#    TEST_WORKERS and RUN_ID come from docker-compose.yml.
CMD ["/bin/sh", "-c", "\
    out=/reports/${RUN_ID:-docker}; mkdir -p $out; \
    ARTIFACTS_DIR=$out/artifacts dotnet test GiteaTests -c Release --no-build --settings GiteaTests/headless.runsettings \
      --results-directory $out \
      --logger 'trx;LogFileName=results.trx' \
      --logger 'html;LogFileName=results.html' \
      --logger \"junit;LogFilePath=$out/junit.xml\" \
      --logger 'console;verbosity=normal' \
      -- NUnit.NumberOfTestWorkers=${TEST_WORKERS:-4}"]
