import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'app-khung-ung-dung',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterOutlet, TranslocoDirective],
  templateUrl: './khung-ung-dung.component.html',
  styleUrl: './khung-ung-dung.component.css',
})
export class KhungUngDungComponent {}
