param location string
param appName string
param environment string
param sqlAdminLogin string
@secure()
param sqlAdminPassword string

resource sqlServer 'Microsoft.Sql/servers@2021-11-01' = {
  name: 'sql-${appName}-${environment}'
  location: location
  properties: {
    administratorLogin: sqlAdminLogin
    administratorLoginPassword: sqlAdminPassword
  }
}

resource sqlDbSlice1 'Microsoft.Sql/servers/databases@2021-11-01' = {
  parent: sqlServer
  name: 'DotnetVS_Slice1'
  location: location
  sku: {
    name: 'Standard'
    tier: 'Standard'
  }
}

resource sqlDbSlice3 'Microsoft.Sql/servers/databases@2021-11-01' = {
  parent: sqlServer
  name: 'DotnetVS_Slice3'
  location: location
  sku: {
    name: 'Standard'
    tier: 'Standard'
  }
}

resource allowAllWindowsAzureIps 'Microsoft.Sql/servers/firewallRules@2021-11-01' = {
  parent: sqlServer
  name: 'AllowAllWindowsAzureIps'
  properties: {
    endIpAddress: '0.0.0.0'
    startIpAddress: '0.0.0.0'
  }
}

output fullyQualifiedDomainName string = sqlServer.properties.fullyQualifiedDomainName
