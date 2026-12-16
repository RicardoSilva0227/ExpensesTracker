import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Api } from '../../api/api';
import { dashboardSummary } from '../../api/functions';
import { DashboardSummary } from '../../api/models';
import { CategoriesStore } from '../categories/categories.store';
import { SettingsStore } from '../settings/settings.store';

type PresetKey = '7d' | '30d' | 'month';

const iso = (d: Date): string =>
  `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;

function presetRange(key: PresetKey): { from: string; to: string } {
  const today = new Date();
  const start = new Date(today);
  if (key === '7d') start.setDate(today.getDate() - 6);
  else if (key === '30d') start.setDate(today.getDate() - 29);
  else start.setDate(1);
  return { from: iso(start), to: iso(today) };
}

@Component({
  selector: 'app-dashboard-page',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPage {
  private readonly api = inject(Api);
  private readonly settings = inject(SettingsStore);
  protected readonly categories = inject(CategoriesStore);

  readonly presets: { key: PresetKey; label: string }[] = [
    { key: '7d', label: '7 days' },
    { key: '30d', label: '30 days' },
    { key: 'month', label: 'This month' },
  ];

  // The date range drives everything below.
  readonly from = signal(presetRange('30d').from);
  readonly to = signal(presetRange('30d').to);

  protected readonly summary = signal<DashboardSummary | null>(null);
  protected readonly loading = signal(false);

  /** Totals mix currencies only when wallets do; shown in the default currency. */
  protected readonly currency = this.settings.defaultCurrencyCode;

  protected readonly balance = computed(() => (this.summary()?.wallets ?? []).reduce((sum, w) => sum + w.balance, 0));
  protected readonly mixedCurrencies = computed(
    () => new Set((this.summary()?.wallets ?? []).map((w) => w.currencyCode)).size > 1,
  );
  protected readonly maxCategoryTotal = computed(() =>
    Math.max(1, ...(this.summary()?.expensesByCategory ?? []).map((c) => c.total)),
  );

  readonly activePreset = computed(
    () =>
      this.presets.find((p) => {
        const r = presetRange(p.key);
        return r.from === this.from() && r.to === this.to();
      })?.key ?? null,
  );

  constructor() {
    void this.settings.ensureLoaded();
    void this.categories.ensureLoaded();
    // Reload whenever the range changes.
    effect(() => {
      void this.load(this.from(), this.to());
    });
  }

  applyPreset(key: PresetKey): void {
    const r = presetRange(key);
    this.from.set(r.from);
    this.to.set(r.to);
  }

  setFrom(value: string): void {
    if (value && value <= this.to()) this.from.set(value);
  }

  setTo(value: string): void {
    if (value && value >= this.from()) this.to.set(value);
  }

  protected barWidth(total: number): string {
    return `${Math.round((total / this.maxCategoryTotal()) * 100)}%`;
  }

  private async load(from: string, to: string): Promise<void> {
    this.loading.set(true);
    try {
      this.summary.set(await this.api.invoke(dashboardSummary, { from, to }));
    } finally {
      this.loading.set(false);
    }
  }
}
