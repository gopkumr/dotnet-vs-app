param location string
param appName string
param environment string

resource acr 'Microsoft.ContainerRegistry/registries@2021-09-01' = {
  name: 'acr${appName}${environment}'
  location: location
  sku: {
    name: 'Basic'
  }
  properties: {
    adminUserEnabled: true
  }
}

output loginServer string = acr.properties.loginServer
output name string = acr.name
output id string = acr.id
