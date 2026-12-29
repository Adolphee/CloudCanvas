import { Component, inject, computed } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';
import { CCTitleStrategy } from './core/layout/page-title/app-title.strategy';
import { Nav } from './core/layout/nav/nav';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
  imports: [Nav, RouterOutlet],
})
export class App {
  loginDisplay = false;
  private readonly pageName = inject(CCTitleStrategy);
  protected readonly authService = inject(AuthService);
  protected readonly isIframe = window !== window.parent && !window.opener;
  protected readonly userName = computed(() => this.authService.userName().trim() ?? 'Guest');
  protected pageTitle = computed(() => this.pageName.value());
  setLoginDisplay() {
    this.loginDisplay = !this.authService.isAuthenticated();
  }
}