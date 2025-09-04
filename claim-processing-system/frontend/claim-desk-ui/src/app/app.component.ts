import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'claim-desk-ui';

  constructor(public auth: AuthService) {}

  hasRole(role: string): boolean {
    const u = this.auth.getCurrentUser();
    return !!u?.roles?.includes(role);
  }
}
