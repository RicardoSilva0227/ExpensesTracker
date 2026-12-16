import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormField, form, max, maxLength, min, pattern, required, submit } from '@angular/forms/signals';
import { SettingsDto } from '../../api/models';
import { DATE_FORMATS, PAGE_SIZES, TIMEZONES } from './settings-options';
import { SettingsStore } from './settings.store';

/** Form model: optional text fields use '' instead of null so inputs can bind to them. */
interface SettingsFormModel {
  defaultCurrencyCode: string;
  dateFormat: string;
  timezone: string;
  /** select value, converted on save */
  defaultPageSize: string;
  useFtp: boolean;
  ftpServer: string;
  ftpPort: number | null;
  ftpUsername: string;
  useSmtp: boolean;
  smtpServer: string;
  smtpPort: number | null;
  smtpUsername: string;
  useFolder: boolean;
  folderAddress: string;
}

@Component({
  selector: 'app-settings-page',
  imports: [FormField],
  templateUrl: './settings.page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: `
    .section-hint { color: var(--text-muted); font-size: 0.85rem; margin-bottom: 1rem; }
    .toggle-row { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 1rem; }
    .toggle-row input { width: auto; }
  `,
})
export class SettingsPage implements OnInit {
  private readonly snackBar = inject(MatSnackBar);
  protected readonly store = inject(SettingsStore);
  protected readonly timezones = TIMEZONES;
  protected readonly dateFormats = DATE_FORMATS;
  protected readonly pageSizes = PAGE_SIZES;
  protected readonly loaded = signal(false);

  protected readonly model = signal<SettingsFormModel>({
    defaultCurrencyCode: 'EUR',
    dateFormat: 'dd/MM/yyyy',
    timezone: 'UTC',
    defaultPageSize: '20',
    useFtp: false,
    ftpServer: '',
    ftpPort: null,
    ftpUsername: '',
    useSmtp: false,
    smtpServer: '',
    smtpPort: null,
    smtpUsername: '',
    useFolder: false,
    folderAddress: '',
  });

  protected readonly settingsForm = form(this.model, (p) => {
    required(p.defaultCurrencyCode);
    required(p.dateFormat);
    required(p.timezone);
    required(p.defaultPageSize);

    required(p.ftpServer, { when: ({ valueOf }) => valueOf(p.useFtp), message: 'Server is required when FTP is on.' });
    maxLength(p.ftpServer, 255);
    min(p.ftpPort, 1, { message: 'Port must be 1–65535.' });
    max(p.ftpPort, 65535, { message: 'Port must be 1–65535.' });
    maxLength(p.ftpUsername, 255);

    required(p.smtpServer, { when: ({ valueOf }) => valueOf(p.useSmtp), message: 'Server is required when email is on.' });
    maxLength(p.smtpServer, 255);
    min(p.smtpPort, 1, { message: 'Port must be 1–65535.' });
    max(p.smtpPort, 65535, { message: 'Port must be 1–65535.' });
    maxLength(p.smtpUsername, 255);

    required(p.folderAddress, { when: ({ valueOf }) => valueOf(p.useFolder), message: 'Folder is required when folder export is on.' });
    maxLength(p.folderAddress, 300);
    pattern(p.defaultCurrencyCode, /^[A-Z]{3}$/);
  });

  async ngOnInit(): Promise<void> {
    await this.store.ensureLoaded();
    const s = this.store.settings();
    if (s) this.model.set(this.toModel(s));
    this.loaded.set(true);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    await submit(this.settingsForm, async () => {
      try {
        await this.store.save(this.toDto(this.model()));
        this.snackBar.open('Settings saved.', 'Close', { duration: 3000 });
      } catch {
        // the error interceptor already showed the message
      }
      return undefined;
    });
  }

  private toModel(s: SettingsDto): SettingsFormModel {
    return {
      defaultCurrencyCode: s.defaultCurrencyCode,
      dateFormat: s.dateFormat,
      timezone: s.timezone,
      defaultPageSize: String(s.defaultPageSize),
      useFtp: s.useFtp,
      ftpServer: s.ftpServer ?? '',
      ftpPort: s.ftpPort ?? null,
      ftpUsername: s.ftpUsername ?? '',
      useSmtp: s.useSmtp,
      smtpServer: s.smtpServer ?? '',
      smtpPort: s.smtpPort ?? null,
      smtpUsername: s.smtpUsername ?? '',
      useFolder: s.useFolder,
      folderAddress: s.folderAddress ?? '',
    };
  }

  private toDto(m: SettingsFormModel): SettingsDto {
    const text = (value: string): string | null => value.trim() || null;
    return {
      defaultCurrencyCode: m.defaultCurrencyCode,
      dateFormat: m.dateFormat,
      timezone: m.timezone,
      defaultPageSize: Number(m.defaultPageSize),
      useFtp: m.useFtp,
      ftpServer: text(m.ftpServer),
      ftpPort: m.ftpPort,
      ftpUsername: text(m.ftpUsername),
      useSmtp: m.useSmtp,
      smtpServer: text(m.smtpServer),
      smtpPort: m.smtpPort,
      smtpUsername: text(m.smtpUsername),
      useFolder: m.useFolder,
      folderAddress: text(m.folderAddress),
    };
  }
}
