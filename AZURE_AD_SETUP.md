# Azure AD Integration Setup Guide

## 🔷 Setting Up Real Azure AD Authentication

### Step 1: Create an Azure AD App Registration

1. **Go to Azure Portal**: https://portal.azure.com
2. **Navigate to**: Azure Active Directory > App registrations
3. **Click**: "New registration"
4. **Configure**:
   - Name: `TechCorp Demo App`
   - Supported account types: `Accounts in this organizational directory only`
   - Redirect URI: `Web` - `http://localhost:7000/auth/azure/callback`

### Step 2: Configure App Registration

1. **Copy Application (client) ID** from the Overview page
2. **Copy Directory (tenant) ID** from the Overview page
3. **Go to**: Certificates & secrets
4. **Create**: New client secret
5. **Copy**: The client secret value (save immediately - it won't show again)

### Step 3: Set API Permissions

1. **Go to**: API permissions
2. **Add permission**: Microsoft Graph
3. **Select**: Delegated permissions
4. **Add**: 
   - `User.Read`
   - `profile`
   - `openid`
   - `email`
5. **Grant admin consent** (if required)

### Step 4: Update .env File

Replace the demo values in your `.env` file:

```env
# Azure AD Configuration (Replace with your values)
AZURE_CLIENT_ID=your-actual-client-id-here
AZURE_CLIENT_SECRET=your-actual-client-secret-here  
AZURE_TENANT_ID=your-actual-tenant-id-here
AZURE_REDIRECT_URI=http://localhost:7000/auth/azure/callback

# SaaS Framework Configuration  
SAAS_AUTH_API_KEY=auth_ea79f3d186064ee99a7f930e
SAAS_RBAC_API_KEY=rbac_2d062f6dc55e477aafae4098
SAAS_BASE_URL=http://localhost:5000
SAAS_TENANT_ID=techcorp

# App Configuration
PORT=7000
```

### Step 5: Test Real Azure AD Authentication

1. **Restart the server**: `npm start`
2. **Open**: http://localhost:7000
3. **Click**: "🔷 Test Azure AD Login" 
4. **You'll be redirected** to real Azure AD login
5. **Sign in** with your Azure AD credentials
6. **You'll be redirected back** with real user information

## 🧪 Demo Mode vs Live Mode

### Demo Mode (Default)
- Uses mock authentication
- No real Azure AD connection required
- Perfect for testing the UI/UX

### Live Mode (With Real Credentials)
- Connects to real Azure AD
- Requires proper app registration
- Returns real user information from Microsoft Graph

## 🔍 Testing Different Scenarios

### Test with Demo Credentials
- Email: `test@yourcompany.onmicrosoft.com`
- Result: Mock Azure AD user created

### Test with Real Azure AD
- Any valid email from your Azure AD tenant
- Result: Real OAuth2 flow with Microsoft

## 🛠️ Troubleshooting

### Common Issues:

1. **"AADSTS50011: The reply URL specified in the request does not match"**
   - Solution: Ensure redirect URI in Azure matches exactly: `http://localhost:7000/auth/azure/callback`

2. **"AADSTS700016: Application not found"**
   - Solution: Check AZURE_CLIENT_ID is correct

3. **"AADSTS7000215: Invalid client secret"**
   - Solution: Check AZURE_CLIENT_SECRET is correct and not expired

4. **"Failed to authenticate with Azure AD"**
   - Solution: Check all environment variables are set correctly

### Debug Mode
Check the console logs for detailed Azure AD authentication information.

## 🎯 What You Can Test

1. **Basic Authentication**: Login with Azure AD credentials
2. **User Information**: View real user profile data from Microsoft Graph
3. **Token Management**: See actual Azure AD access tokens
4. **Error Handling**: Test various failure scenarios
5. **Integration**: See how Azure AD works alongside SaaS framework auth

## 🔐 Security Notes

- Never commit real client secrets to version control
- Use environment variables for all sensitive configuration
- Rotate client secrets regularly
- Consider using certificate-based authentication for production
