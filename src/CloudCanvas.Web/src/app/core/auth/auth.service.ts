import { Inject, Injectable, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { AccountInfo, EventType, InteractionStatus, InteractionType, AuthenticationResult, RedirectRequest, PopupRequest, EventMessage } from '@azure/msal-browser';
import { filter, map, merge, startWith } from 'rxjs';
import {
    MsalService,
    MsalBroadcastService,
    MSAL_GUARD_CONFIG,
    MsalGuardConfiguration,
  } from '@azure/msal-angular';

const ACCOUNT_EVENTS = new Set<EventType>([
  EventType.LOGIN_SUCCESS,
  EventType.ACQUIRE_TOKEN_SUCCESS,
  EventType.ACQUIRE_TOKEN_FAILURE,
  EventType.LOGOUT_FAILURE,
  EventType.ACQUIRE_TOKEN_START,
  EventType.LOGOUT_SUCCESS
]);

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly msal = inject(MsalService);
  private readonly broadcast = inject(MsalBroadcastService);
  private readonly guardConfig = inject<MsalGuardConfiguration>(MSAL_GUARD_CONFIG);
  private readonly account = toSignal(
    merge(
      this.broadcast.msalSubject$.pipe(filter((m) => ACCOUNT_EVENTS.has(m.eventType))),
      this.broadcast.inProgress$.pipe(filter((s) => s === InteractionStatus.None)),
    ).pipe(
      map(() => this.resolveAccount()),
      startWith(this.msal.instance.getActiveAccount()),
    ),
    { requireSync: true },
  );

  readonly isAuthenticated = computed(() => this.account() !== null);
  readonly userName = computed(() => this.account()?.name ?? '');

  readonly busy = toSignal(
    this.broadcast.inProgress$.pipe(map((s) => s !== InteractionStatus.None)),
    { initialValue: true },
  );

  constructor() {
    this.refresh();

    this.broadcast.inProgress$
      .pipe(
        filter(s => s === InteractionStatus.None),
        takeUntilDestroyed(),
      )
      .subscribe(() => this.refresh());

    this.broadcast.msalSubject$
      .pipe(
        filter(m => m.eventType === EventType.LOGOUT_SUCCESS),
        takeUntilDestroyed(),
      )
      .subscribe(() => this.refresh());
  }

  public resolveAccount(): AccountInfo | null {
    const instance = this.msal.instance;
    const all = instance.getAllAccounts();
    if (!instance.getActiveAccount() && all.length > 0) {
      instance.setActiveAccount(all[0]);
    }
    console.log('Active account:', instance.getActiveAccount()); // TODO: Remove this debug log after confirming the active account is set correctly
    return instance.getActiveAccount();
  }

    checkAndSetActiveAccount() {
      /**
       * If no active account set but there are accounts signed in, sets first account to active account
       * To use active account set here, subscribe to inProgress$ first in your component
       * Note: Basic usage demonstrated. Your app may require more complicated account selection logic
       */
      let activeAccount = this.msal.instance.getActiveAccount();

      if (!activeAccount && this.msal.instance.getAllAccounts().length > 0) {
        let accounts = this.msal.instance.getAllAccounts();
        // add your code for handling multiple accounts here
        this.msal.instance.setActiveAccount(accounts[0]);
        }
        
        console.log('Active account after check:', this.msal.instance.getActiveAccount()); // TODO: Remove this debug log after confirming the active account is set correctly
    }
    
    subscribeToMsalEvents() {
      this.broadcast.msalSubject$
        .pipe(
          filter((msg: EventMessage) => ACCOUNT_EVENTS.has(msg.eventType))
        )
        .subscribe((result: EventMessage) => {
          this.checkAndSetActiveAccount();
        });

        // subscribe to MSAL events 
        this.broadcast.inProgress$
        .pipe(
            filter(
            (status: InteractionStatus) => status === InteractionStatus.None
            ),
            takeUntilDestroyed()
        )
        .subscribe(() => {
            this.checkAndSetActiveAccount();
        });

        this.broadcast.msalSubject$
        .pipe(
            filter(
            (msg: EventMessage) => msg.eventType === EventType.LOGOUT_SUCCESS
            ),
            takeUntilDestroyed()
        )
        .subscribe((result: EventMessage) => {
            this.checkAndSetActiveAccount();
        });

        this.broadcast.msalSubject$
        .pipe(
            filter(
            (msg: EventMessage) => msg.eventType === EventType.LOGIN_SUCCESS
            ),
            takeUntilDestroyed()
        )
        .subscribe((result: EventMessage) => {
            const payload = result.payload as AuthenticationResult;
            this.msal.instance.setActiveAccount(payload.account);
        });
    }

    login() {
      if (this.guardConfig.interactionType === InteractionType.Popup) {
        if (this.guardConfig.authRequest) {
          this.msal.loginPopup({
            ...this.guardConfig.authRequest,
          } as PopupRequest)
            .subscribe((response: AuthenticationResult) => {
              this.msal.instance.setActiveAccount(response.account);
            });
        } else {
          this.msal.loginPopup()
            .subscribe((response: AuthenticationResult) => {
              this.msal.instance.setActiveAccount(response.account);
            }); 
        }
      } else {
        if (this.guardConfig.authRequest) {
          this.msal.loginRedirect({
            ...this.guardConfig.authRequest,
          } as RedirectRequest);
        } else {
          this.msal.loginRedirect();
        }
      }
      console.log(this.msal.instance.getActiveAccount());
    }

    logout() {

      if (this.guardConfig.interactionType === InteractionType.Popup) {
        this.msal.logoutPopup({
          account: this.msal.instance.getActiveAccount(),
        });
      } else {
        this.msal.logoutRedirect({
          account: this.msal.instance.getActiveAccount(),
        });
      }
    }

    loginRedirect() {
      if (this.guardConfig.authRequest) {
        this.msal.loginRedirect({ ...this.guardConfig.authRequest } as RedirectRequest);
      } else {
        this.msal.loginRedirect();
      }
    }

    loginPopup() {
      const request = this.guardConfig.authRequest
        ? ({ ...this.guardConfig.authRequest } as PopupRequest)
        : undefined;
      this.msal.loginPopup(request).subscribe((response: AuthenticationResult) => {
        this.msal.instance.setActiveAccount(response.account);
      });
    }

    readonly displayName = signal<string | null>(null);

    private refresh() {
        const account = this.msal.instance.getActiveAccount()
            ?? this.msal.instance.getAllAccounts()[0]
            ?? null;
        if (account) this.msal.instance.setActiveAccount(account);
        this.displayName.set(account?.name ?? null);
    }
}