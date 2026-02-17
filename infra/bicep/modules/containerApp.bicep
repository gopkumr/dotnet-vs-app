param location string
param appName string
param environment string
param containerAppEnvId string
param containerImage string
param containerPort int = 8080
param registryServer string
param registryUsername string
@secure()
param registryPassword string
@secure()
param sqlConnectionStringSlice1 string
@secure()
param sqlConnectionStringSlice3 string

resource containerApp 'Microsoft.App/containerApps@2022-03-01' = {
  name: 'ca-${appName}-${environment}'
  location: location
  properties: {
    managedEnvironmentId: containerAppEnvId
    configuration: {
      ingress: {
        external: true
        targetPort: containerPort
        allowInsecure: false
        transport: 'auto'
      }
      secrets: [
        {
          name: 'container-registry-password'
          value: registryPassword
        }
        {
          name: 'sql-conn-str-slice1'
          value: sqlConnectionStringSlice1
        }
        {
          name: 'sql-conn-str-slice3'
          value: sqlConnectionStringSlice3
        }
      ]
      registries: [
        {
          server: registryServer
          username: registryUsername
          passwordSecretRef: 'container-registry-password'
        }
      ]
    }
    template: {
      containers: [
        {
          name: 'backend-api'
          image: containerImage
          env: [
            {
              name: 'ConnectionStrings__Slice1Db'
              secretRef: 'sql-conn-str-slice1'
            }
            {
              name: 'ConnectionStrings__Slice3Db'
              secretRef: 'sql-conn-str-slice3'
            }
            {
              name: 'ASPNETCORE_ENVIRONMENT'
              value: 'Production' 
            }
          ]
        }
      ]
    }
  }
}

output fqdn string = containerApp.properties.configuration.ingress.fqdn
