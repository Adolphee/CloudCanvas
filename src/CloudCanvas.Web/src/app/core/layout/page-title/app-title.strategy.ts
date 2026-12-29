import { inject, Injectable, signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class CCTitleStrategy extends TitleStrategy {
  private readonly title = inject(Title);
  private _value = signal<string>('');
  readonly value = this._value.asReadonly();

  override updateTitle(snapshot: RouterStateSnapshot): void {
    const pageTitle = "CloudCanvas - " + (this.buildTitle(snapshot) ?? 'Home');
    this._value.set(pageTitle);
    this.title.setTitle(pageTitle);
  }
}