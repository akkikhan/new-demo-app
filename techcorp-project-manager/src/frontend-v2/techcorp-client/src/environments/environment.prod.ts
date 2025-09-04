export const environment = {
  production: true,
  apiUrl: 'https://your-production-api.com/api',
  apiUrlHttp: 'https://your-production-api.com/api',
  auth: {
    domain: 'your-auth0-domain.auth0.com',
    clientId: 'your-production-client-id',
    audience: 'https://your-production-api.com',
    redirectUri: window.location.origin,
    enabled: true
  }
};
