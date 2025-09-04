import { Injectable } from '@angular/core';
import { PublicClientApplication, Configuration, AccountInfo, AuthenticationResult, SilentRequest } from '@azure/msal-browser';

@Injectable({ providedIn: 'root' })
export class MsalService {
  private pca?: PublicClientApplication;
  private account?: AccountInfo;

  // Toggle AAD with an env flag if desired
  private enabled = true; // set false to disable AAD path

  private clientId = '00000000-0000-0000-0000-000000000000';
  private authority = 'https://login.microsoftonline.com/common';
  private redirectUri = window.location.origin;
  private apiScope = 'api://00000000-0000-0000-0000-000000000000/.default';

  constructor() {
    if (!this.enabled) return;
    const config: Configuration = {
      auth: {
        clientId: this.clientId,
        authority: this.authority,
        redirectUri: this.redirectUri
      },
      cache: { cacheLocation: 'localStorage' }
    };
    this.pca = new PublicClientApplication(config);
    const accounts = this.pca.getAllAccounts();
    if (accounts?.length) {
      this.account = accounts[0];
    }
  }

  isEnabled() { return this.enabled && !!this.pca; }
  isLoggedIn() { return !!this.account; }

  async login(): Promise<void> {
    if (!this.pca) return;
    const res = await this.pca.loginPopup({ scopes: [this.apiScope] });
    this.account = res.account || undefined;
  }

  async logout(): Promise<void> {
    if (!this.pca || !this.account) return;
    await this.pca.logoutPopup({ account: this.account });
    this.account = undefined;
  }

  async acquireToken(): Promise<string | null> {
    if (!this.pca || !this.account) return null;
    const silent: SilentRequest = {
      account: this.account,
      scopes: [this.apiScope]
    };
    try {
      const result: AuthenticationResult = await this.pca.acquireTokenSilent(silent);
      return result.accessToken;
    } catch {
      try {
        const result = await this.pca.acquireTokenPopup({ scopes: [this.apiScope] });
        return result.accessToken;
      } catch {
        return null;
      }
    }
  }
}

