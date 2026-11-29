import { ChangeDetectionStrategy, Component } from '@angular/core';
import { KhungUngDungComponent } from './layout/khung-ung-dung/khung-ung-dung.component';

@Component({
  selector: 'app-root',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [KhungUngDungComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent {}
