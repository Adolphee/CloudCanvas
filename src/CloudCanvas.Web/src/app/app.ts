import { Component, OnInit, Inject, OnDestroy } from '@angular/core';
  import { Subject } from 'rxjs';
  import { RouterLink, RouterOutlet } from '@angular/router';
  import { MatToolbarModule } from '@angular/material/toolbar';
  import { MatButtonModule } from '@angular/material/button';
  import { MatMenuModule } from '@angular/material/menu';
  import {MatSlideToggle} from '@angular/material/slide-toggle';
import { AuthService } from './core/auth/auth.service';
  @Component({
    selector: 'app-root',
    templateUrl: './app.html',
    styleUrls: ['./app.scss'],
    imports: [RouterOutlet, MatToolbarModule, MatMenuModule, RouterLink, MatSlideToggle, MatButtonModule],
  })
  export class App implements OnInit, OnDestroy {
    title = 'CloudCanvas';
    loginDisplay = true;
    isIframe = false;
    
    private readonly _destroying$ = new Subject<void>();

    constructor(
      @Inject(AuthService) private authService: AuthService
    ) { 
      this.title = 'CloudCanvas - ' + this.authService.userName();
    } 

    ngOnInit(): void {
      this.isIframe = window !== window.parent && !window.opener;
      this.authService.checkAndSetActiveAccount();
      this.setLoginDisplay();
    }
    
    setLoginDisplay() {
      this.loginDisplay = !this.authService.isAuthenticated();
    }

    // unsubscribe to events when component is destroyed
    ngOnDestroy(): void {
      this._destroying$.next(undefined);
      this._destroying$.complete();
    }
  }