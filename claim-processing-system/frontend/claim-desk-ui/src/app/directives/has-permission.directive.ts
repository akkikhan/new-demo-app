import { Directive, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { AuthService } from '../services/auth.service';

@Directive({ selector: '[appHasPermission]', standalone: true })
export class HasPermissionDirective {
  private required: string[] = [];
  constructor(private tpl: TemplateRef<any>, private vcr: ViewContainerRef, private auth: AuthService) {}

  @Input()
  set appHasPermission(val: string | string[]) {
    this.required = Array.isArray(val) ? val : [val];
    this.update();
  }

  private update() {
    const user = this.auth.getCurrentUser();
    const perms: string[] = user?.permissions || [];
    const ok = this.required.length === 0 || this.required.some(p => perms.includes(p));
    this.vcr.clear();
    if (ok) this.vcr.createEmbeddedView(this.tpl);
  }
}

