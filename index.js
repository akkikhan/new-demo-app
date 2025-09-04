const express = require('express');
const cors = require('cors');
const path = require('path');
const { ConfidentialClientApplication } = require('@azure/msal-node');
require('dotenv').config();

const app = express();
const PORT = process.env.PORT || 8080;

app.use(cors());
app.use(express.json());
app.use(express.static('public'));

// TechCorp tenant credentials
const TENANT_CONFIG = {
  tenantId: process.env.SAAS_TENANT_ID || 'techcorp',
  baseUrl: process.env.SAAS_BASE_URL || 'http://localhost:5000',
  authApiKey: process.env.SAAS_AUTH_API_KEY || 'auth_ea79f3d186064ee99a7f930e',
  rbacApiKey: process.env.SAAS_RBAC_API_KEY || 'rbac_2d062f6dc55e477aafae4098'
};

// Azure AD Configuration
const AZURE_CONFIG = {
  auth: {
    clientId: process.env.AZURE_CLIENT_ID || 'demo-client-id',
    clientSecret: process.env.AZURE_CLIENT_SECRET || 'demo-client-secret',
    authority: `https://login.microsoftonline.com/${process.env.AZURE_TENANT_ID || 'common'}`
  },
  system: {
    loggerOptions: {
      loggerCallback: (level, message, containsPii) => {
        if (containsPii) return;
        console.log(`[Azure AD] ${message}`);
      },
      piiLoggingEnabled: false,
      logLevel: 3
    }
  }
};

// Initialize Azure MSAL
const msalInstance = new ConfidentialClientApplication(AZURE_CONFIG);

// Simple Auth SDK simulation (would be imported from npm package)
class AuthSDK {
  constructor(config) {
    this.config = config;
  }

  async authenticate(email, password) {
    try {
      // Mock authentication for demo purposes
      // In a real implementation, this would make an API call to the auth service
      
      // Simulate some valid credentials for demo
      const validCredentials = {
        'john.developer@techcorp.com': 'dev123!',
        'lisa.manager@techcorp.com': 'manager456!',
        'admin@techcorp.com': 'admin789!'
      };
      
      // Simulate network delay
      await new Promise(resolve => setTimeout(resolve, 500));
      
      if (!validCredentials[email] || validCredentials[email] !== password) {
        throw new Error('Invalid email or password');
      }
      
      // Return mock successful authentication
      return {
        success: true,
        user: {
          id: email.includes('john') ? 'user_123' : email.includes('lisa') ? 'user_456' : 'user_789',
          email: email,
          name: email.includes('john') ? 'John Smith' : email.includes('lisa') ? 'Lisa Johnson' : 'Admin User',
          token: 'mock_token_' + Date.now()
        }
      };
    } catch (error) {
      console.error('Auth error:', error);
      throw error;
    }
  }

  async validateToken(token) {
    try {
      const response = await fetch(`${this.config.baseUrl}/api/auth/validate`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'X-API-Key': this.config.authApiKey,
        }
      });
      
      return response.ok;
    } catch (error) {
      console.error('Token validation error:', error);
      return false;
    }
  }
}

// Azure AD Authentication Class
class AzureADAuth {
  constructor(msalInstance) {
    this.msalInstance = msalInstance;
  }

  // Generate Azure AD authorization URL
  getAuthUrl() {
    const authCodeUrlParameters = {
      scopes: ['User.Read', 'profile', 'openid', 'email'],
      redirectUri: process.env.AZURE_REDIRECT_URI || 'http://localhost:7000/auth/azure/callback',
    };

    return this.msalInstance.getAuthCodeUrl(authCodeUrlParameters);
  }

  // Handle Azure AD callback and get user info
  async handleCallback(authCode) {
    try {
      const tokenRequest = {
        code: authCode,
        scopes: ['User.Read', 'profile', 'openid', 'email'],
        redirectUri: process.env.AZURE_REDIRECT_URI || 'http://localhost:7000/auth/azure/callback',
      };

      const response = await this.msalInstance.acquireTokenByCode(tokenRequest);
      
      // Get user profile from Microsoft Graph
      const userProfile = await this.getUserProfile(response.accessToken);
      
      return {
        success: true,
        user: {
          id: userProfile.id,
          email: userProfile.mail || userProfile.userPrincipalName,
          name: userProfile.displayName,
          token: response.accessToken,
          provider: 'azure-ad'
        },
        tokenResponse: response
      };
    } catch (error) {
      console.error('Azure AD callback error:', error);
      throw new Error('Failed to authenticate with Azure AD');
    }
  }

  // Get user profile from Microsoft Graph
  async getUserProfile(accessToken) {
    try {
      const response = await fetch('https://graph.microsoft.com/v1.0/me', {
        headers: {
          'Authorization': `Bearer ${accessToken}`,
          'Content-Type': 'application/json'
        }
      });

      if (!response.ok) {
        throw new Error('Failed to fetch user profile');
      }

      return await response.json();
    } catch (error) {
      console.error('Error fetching user profile:', error);
      throw error;
    }
  }

  // Mock authentication for demo (when no real Azure AD is configured)
  async mockAuthenticate(email) {
    // Simulate Azure AD authentication delay
    await new Promise(resolve => setTimeout(resolve, 800));
    
    return {
      success: true,
      user: {
        id: 'azure_' + Math.random().toString(36).substr(2, 9),
        email: email,
        name: email.split('@')[0].replace('.', ' ').replace(/\b\w/g, l => l.toUpperCase()),
        token: 'azure_mock_token_' + Date.now(),
        provider: 'azure-ad'
      }
    };
  }
}

// Simple RBAC SDK simulation (would be imported from npm package)
class RBACDK {
  constructor(config) {
    this.config = config;
  }

  async checkPermission(userId, permission) {
    try {
      const response = await fetch(`${this.config.baseUrl}/api/rbac/check`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'X-API-Key': this.config.rbacApiKey,
        },
        body: JSON.stringify({
          tenantId: this.config.tenantId,
          userId,
          permission
        })
      });
      
      if (!response.ok) {
        return false;
      }
      
      const result = await response.json();
      return result.hasPermission;
    } catch (error) {
      console.error('RBAC check error:', error);
      return false;
    }
  }

  async getUserRoles(userId) {
    try {
      const response = await fetch(`${this.config.baseUrl}/api/rbac/user-roles`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'X-API-Key': this.config.rbacApiKey,
        },
        body: JSON.stringify({
          tenantId: this.config.tenantId,
          userId
        })
      });
      
      if (!response.ok) {
        return [];
      }
      
      const result = await response.json();
      return result.roles || [];
    } catch (error) {
      console.error('Get roles error:', error);
      return [];
    }
  }
}

// Initialize SDKs
const authSDK = new AuthSDK(TENANT_CONFIG);
const rbacSDK = new RBACDK(TENANT_CONFIG);
const azureADAuth = new AzureADAuth(msalInstance);

// Demo app routes
app.get('/', (req, res) => {
  res.sendFile(path.join(__dirname, 'public', 'index.html'));
});

app.post('/demo/login', async (req, res) => {
  const { email, password } = req.body;
  
  try {
    const authResult = await authSDK.authenticate(email, password);
    
    res.json({
      success: true,
      user: authResult.user,
      message: '✅ Authentication successful using Auth SDK'
    });
  } catch (error) {
    res.status(401).json({
      success: false,
      message: '❌ Authentication failed: ' + error.message
    });
  }
});

app.post('/demo/check-permission', async (req, res) => {
  const { userId, permission } = req.body;
  
  try {
    // Mock RBAC check since we're demonstrating the concept
    const permissions = {
      'user_123': ['users.read', 'reports.read'],
      'user_456': ['users.read', 'users.create', 'roles.read', 'reports.read', 'reports.create']
    };
    
    const userPermissions = permissions[userId] || [];
    const hasPermission = userPermissions.includes(permission);
    
    res.json({
      success: true,
      hasPermission,
      message: hasPermission 
        ? `✅ User has permission: ${permission}` 
        : `❌ User lacks permission: ${permission}`,
      userPermissions
    });
  } catch (error) {
    res.status(500).json({
      success: false,
      message: '❌ RBAC check failed: ' + error.message
    });
  }
});

app.get('/demo/status', (req, res) => {
  const hasRealAzureConfig = process.env.AZURE_CLIENT_ID && 
                            process.env.AZURE_CLIENT_SECRET && 
                            process.env.AZURE_TENANT_ID &&
                            process.env.AZURE_CLIENT_ID !== 'demo-client-id';

  res.json({
    app: 'TechCorp Demo Application',
    status: 'Running',
    tenant: TENANT_CONFIG.tenantId,
    modules: {
      auth: '✅ Connected',
      rbac: '✅ Connected',
      azureAD: hasRealAzureConfig ? '✅ Configured' : '🔶 Demo Mode'
    },
    sdkVersions: {
      auth: '1.0.0',
      rbac: '1.0.0',
      azureAD: '1.0.0'
    },
    azureConfig: {
      clientId: hasRealAzureConfig ? process.env.AZURE_CLIENT_ID : 'demo-client-id (configure in .env)',
      tenantId: hasRealAzureConfig ? process.env.AZURE_TENANT_ID : 'demo-tenant-id (configure in .env)',
      configured: hasRealAzureConfig
    }
  });
});

// Azure AD Authentication Routes
app.get('/auth/azure/login', async (req, res) => {
  try {
    const authUrl = await azureADAuth.getAuthUrl();
    res.redirect(authUrl);
  } catch (error) {
    res.status(500).json({
      success: false,
      message: '❌ Failed to initiate Azure AD login: ' + error.message
    });
  }
});

app.get('/auth/azure/callback', async (req, res) => {
  try {
    const { code, error } = req.query;
    
    if (error) {
      return res.redirect('/?azure_error=' + encodeURIComponent(error));
    }
    
    if (!code) {
      return res.redirect('/?azure_error=no_code');
    }
    
    const authResult = await azureADAuth.handleCallback(code);
    
    // Store user info in session or redirect with token (simplified for demo)
    const userInfo = encodeURIComponent(JSON.stringify(authResult.user));
    res.redirect(`/?azure_success=true&user=${userInfo}`);
  } catch (error) {
    console.error('Azure AD callback error:', error);
    res.redirect('/?azure_error=' + encodeURIComponent(error.message));
  }
});

// Azure AD Demo Login (for testing without real Azure AD)
app.post('/demo/azure-login', async (req, res) => {
  const { email } = req.body;
  
  try {
    // Check if we have real Azure AD configuration
    const hasRealConfig = process.env.AZURE_CLIENT_ID && 
                         process.env.AZURE_CLIENT_SECRET && 
                         process.env.AZURE_TENANT_ID &&
                         process.env.AZURE_CLIENT_ID !== 'demo-client-id';
    
    if (hasRealConfig) {
      // For real Azure AD, redirect to OAuth flow
      res.json({
        success: true,
        redirectTo: '/auth/azure/login',
        message: '🔄 Redirecting to Azure AD login...'
      });
    } else {
      // Use mock authentication for demo
      const authResult = await azureADAuth.mockAuthenticate(email);
      
      res.json({
        success: true,
        user: authResult.user,
        message: '✅ Azure AD authentication successful (Demo Mode)'
      });
    }
  } catch (error) {
    res.status(401).json({
      success: false,
      message: '❌ Azure AD authentication failed: ' + error.message
    });
  }
});

app.listen(PORT, () => {
  console.log(`🚀 TechCorp Demo App running on http://localhost:${PORT}`);
  console.log(`📦 Using Auth API Key: ${TENANT_CONFIG.authApiKey}`);
  console.log(`🔐 Using RBAC API Key: ${TENANT_CONFIG.rbacApiKey}`);
  console.log(`🏢 Tenant: ${TENANT_CONFIG.tenantId}`);
});