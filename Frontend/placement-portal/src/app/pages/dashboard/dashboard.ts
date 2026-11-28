import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {

  name = localStorage.getItem('name') || 'User';
  roles: string[] = JSON.parse(localStorage.getItem('roles') || '[]');

  constructor(private router: Router) { }

  logout(): void {
    localStorage.clear();
    this.router.navigate(['/login']);
  }
}
