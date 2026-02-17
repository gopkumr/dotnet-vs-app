param location string = resourceGroup().location
param appName string = 'dotnetvs'
param environment string = 'dev'
param sqlAdminLogin string = 'sqladmin'
@secure()
param sqlAdminPassword string

module logAnalytics 'modules/logAnalytics.bicep' = {
  name: 'logAnalytics'
  params: {
    location: location
    appName: appName
    environment: environment
  }
}

module acr 'modules/containerRegistry.bicep' = {
  name: 'acr'
  params: {
    location: location
    appName: appName
    environment: environment
  }
}

module sql 'modules/sql.bicep' = {
  name: 'sql'
  params: {
    location: location
    appName: appName
    environment: environment
    sqlAdminLogin: sqlAdminLogin
    sqlAdminPassword: sqlAdminPassword
  }
}

module containerAppEnv 'modules/containerAppEnv.bicep' = {
  name: 'containerAppEnv'
  params: {
    location: location
    appName: appName
    environment: environment
    logAnalyticsWorkspaceId: logAnalytics.outputs.id
  }
}

// Note: This is a placeholder for the actual container app deployment.
// In a real pipeline, you'd likely deploy this after building and pushing the image.
// Or pass a default 'hello world' image initially.
module containerApp 'modules/containerApp.bicep' = {
  name: 'containerApp'
  params: {
    location: location
    appName: appName
    environment: environment
    containerAppEnvId: containerAppEnv.outputs.id
    containerImage: 'mcr.microsoft.com/azuredocs/containerapps-helloworld:latest' // Placeholder
    registryServer: acr.outputs.loginServer
    registryUsername: acr.outputs.name
    registryPassword: listCredentials(acr.outputs.id, '2021-09-01').passwords[0].value
    sqlConnectionStringSlice1: 'Server=tcp:${sql.outputs.fullyQualifiedDomainName},1433;Initial Catalog=DotnetVS_Slice1;Persist Security Info=False;User ID=${sqlAdminLogin};Password=${sqlAdminPassword};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'
    sqlConnectionStringSlice3: 'Server=tcp:${sql.outputs.fullyQualifiedDomainName},1433;Initial Catalog=DotnetVS_Slice3;Persist Security Info=False;User ID=${sqlAdminLogin};Password=${sqlAdminPassword};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'
  }
}

module staticWebApp 'modules/staticWebApp.bicep' = {
  name: 'staticWebApp'
  params: {
    location: 'eastus2' // SWA is global/regional but limited regions
    appName: appName
    environment: environment
  }
}

output acrLoginServer string = acr.outputs.loginServer
output backendFqdn string = containerApp.outputs.fqdn
output frontendHostname string = staticWebApp.outputs.defaultHostname
