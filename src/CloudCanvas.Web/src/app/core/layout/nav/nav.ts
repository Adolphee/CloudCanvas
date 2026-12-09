import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatToolbar } from '@angular/material/toolbar';
import { MatButton } from '@angular/material/button';
import { AuthService } from '../../auth/auth.service';
import { NAV_ITEMS } from './nav-items';

@Component({
  selector: 'app-nav',
  imports: [RouterLink, RouterLinkActive, MatToolbar, MatButton],
  templateUrl: './nav.html',
})
export class Nav {
  protected readonly auth = inject(AuthService);
  protected readonly items = computed(() =>
    NAV_ITEMS.filter(i => !i.requiresAuth),
  );
}