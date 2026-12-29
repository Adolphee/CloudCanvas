import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatToolbar } from '@angular/material/toolbar';
import { MatButton } from '@angular/material/button';
import { AuthService } from '../../auth/auth.service';
import { NAV_ITEMS } from './nav-items';
import { CCTitleStrategy } from '../page-title/app-title.strategy';
import { MatMenu } from '@angular/material/menu';
import { MatSlideToggle } from '@angular/material/slide-toggle';

@Component({
  selector: 'app-nav',
  styleUrls: ['./nav.scss'],
  imports: [RouterLink, RouterLinkActive, MatMenu, MatButton, MatSlideToggle, MatToolbar, MatButton],
  templateUrl: './nav.html',
})
export class Nav {
  protected readonly auth = inject(AuthService);
  private readonly pageName = inject(CCTitleStrategy);
  protected pageTitle = computed(() => this.pageName.value());
  protected readonly items = computed(() => {
    if(!this.auth.isAuthenticated()) return NAV_ITEMS.filter(i => !i.requiresAuth);
    else return NAV_ITEMS;
  });
}