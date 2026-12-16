import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../../api/api';
import { currenciesList, settingsGet, settingsUpdate } from '../../api/functions';
import { CurrencyResponse, SettingsDto } from '../../api/models';

/** App settings and the currency list. Loaded once and shared by every feature. */
@Injectable({ providedIn: 'root' })
export class SettingsStore {
  private readonly api = inject(Api);
  private loading: Promise<void> | null = null;

  readonly settings = signal<SettingsDto | null>(null);
  readonly currencies = signal<CurrencyResponse[]>([]);

  readonly defaultPageSize = computed(() => this.settings()?.defaultPageSize ?? 20);
  readonly defaultCurrencyCode = computed(() => this.settings()?.defaultCurrencyCode ?? 'EUR');

  ensureLoaded(): Promise<void> {
    this.loading ??= this.load().catch((error: unknown) => {
      this.loading = null; // let the next caller try again
      throw error;
    });
    return this.loading;
  }

  async save(body: SettingsDto): Promise<void> {
    this.settings.set(await this.api.invoke(settingsUpdate, { body }));
  }

  private async load(): Promise<void> {
    const [settings, currencies] = await Promise.all([
      this.api.invoke(settingsGet),
      this.api.invoke(currenciesList),
    ]);
    this.settings.set(settings);
    this.currencies.set(currencies);
  }
}
