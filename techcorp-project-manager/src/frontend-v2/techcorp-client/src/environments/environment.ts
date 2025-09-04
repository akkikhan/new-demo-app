export const environment = {
  production: false,
  apiUrl: 'https://localhost:7002/api',
  apiUrlHttp: 'http://localhost:5002/api',
  auth: {
    domain: 'your-auth0-domain.auth0.com', // Replace with your Auth0 domain
    clientId: 'your-client-id',             // Replace with your Auth0 client ID
    audience: 'https://localhost:7002',      // Your API identifier
    redirectUri: window.location.origin,
    enabled: false // Set to true to enable authentication
  }
};
