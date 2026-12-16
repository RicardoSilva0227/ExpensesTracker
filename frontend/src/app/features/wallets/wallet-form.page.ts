import { ChangeDetectionStrategy, Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormField, form, maxLength, pattern, required, submit } from '@angular/forms/signals';
import { SettingsStore } from '../settings/settings.store';
import { WalletsStore } from './wallets.store';

interface WalletFormModel {
  name: string;
  currencyCode: string;
  openingBalance: number | null;
}

@Component({
  selector: 'app-wallet-form-page',
  imports: [FormField, RouterLink],
  templateUrl: './wallet-form.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WalletFormPage implements OnInit {
  private readonly store = inject(WalletsStore);
  private readonly router = inject(Router);

  readonly id = input<string>();
  protected readonly isEdit = computed(() => !!this.id());
  protected readonly loaded = signal(false);
  protected readonly settings = inject(SettingsStore);

  protected readonly model = signal<WalletFormModel>({ name: '', currencyCode: 'EUR', openingBalance: 0 });

  protected readonly walletForm = form(this.model, (p) => {
    required(p.name, { message: 'Name is required.' });
    maxLength(p.name, 100, { message: 'At most 100 characters.' });
    required(p.currencyCode, { message: 'Currency is required.' });
    pattern(p.currencyCode, /^[A-Za-z]{3}$/, { message: 'Use a 3-letter code, e.g. EUR.' });
  });

  async ngOnInit(): Promise<void> {
    await this.settings.ensureLoaded();
    const id = this.id();
    if (id) {
      await this.store.load();
      const wallet = this.store.byId().get(Number(id));
      if (wallet) {
        this.model.set({ name: wallet.name, currencyCode: wallet.currencyCode, openingBalance: wallet.openingBalance });
      }
    } else {
      this.model.update((m) => ({ ...m, currencyCode: this.settings.defaultCurrencyCode() }));
    }
    this.loaded.set(true);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    await submit(this.walletForm, async () => {
      const m = this.model();
      const id = this.id();
      try {
        if (id) {
          await this.store.update(Number(id), { name: m.name.trim(), currencyCode: m.currencyCode.toUpperCase() });
        } else {
          await this.store.create({
            name: m.name.trim(),
            currencyCode: m.currencyCode.toUpperCase(),
            openingBalance: m.openingBalance ?? 0,
          });
        }
      } catch {
        return undefined; // the error interceptor already showed the message
      }
      await this.router.navigate(['/wallets']);
      return undefined;
    });
  }
}
