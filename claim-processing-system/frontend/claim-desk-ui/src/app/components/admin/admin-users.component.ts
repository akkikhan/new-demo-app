import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  standalone: true,
  selector: 'app-admin-users',
  imports: [CommonModule, FormsModule],
  template: `
  <div class="container">
    <h2>Users</h2>
    <table>
      <thead><tr><th>Name</th><th>Email</th><th>Roles</th><th>Assign</th></tr></thead>
      <tbody>
        <tr *ngFor="let u of users">
          <td>{{ u.name }}</td>
          <td>{{ u.email }}</td>
          <td>{{ u.roles?.join(', ') }}</td>
          <td>
            <select multiple [(ngModel)]="u._newRoles">
              <option *ngFor="let r of roles" [value]="r.id">{{ r.name }}</option>
            </select>
            <button (click)="assign(u)">Save</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
  `
})
export class AdminUsersComponent implements OnInit {
  users: any[] = [];
  roles: any[] = [];
  api = 'http://localhost:7000/api';

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.load();
  }

  load() {
    this.http.get<any>(`${this.api}/users?page=1&pageSize=50`).subscribe(r => this.users = r.items);
    this.http.get<any[]>(`${this.api}/users/roles`).subscribe(r => this.roles = r);
  }

  assign(u: any) {
    const body = { roleIds: (u._newRoles || []) }; 
    this.http.post(`${this.api}/users/${u.id}/assign-roles`, body).subscribe(() => this.load());
  }
}

