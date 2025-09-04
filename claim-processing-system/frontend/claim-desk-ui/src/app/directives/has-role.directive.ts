import { Directive, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { AuthService } from '../services/auth.service';

@Directive({ selector: '[appHasRole]', standalone: true })
export class HasRoleDirective {
  private rolesReq: string[] = [];
  constructor(private tpl: TemplateRef<any>, private vcr: ViewContainerRef, private auth: AuthService) {}

  @Input()
  set appHasRole(val: string | string[]) {
    this.rolesReq = Array.isArray(val) ? val : [val];
    this.update();
  }

  private update() {
    const user = this.auth.getCurrentUser();
    const roles: string[] = user?.roles || [];
    const ok = this.rolesReq.length === 0 || this.rolesReq.some(r => roles.includes(r));
    this.vcr.clear();
    if (ok) this.vcr.createEmbeddedView(this.tpl);
  }
}

