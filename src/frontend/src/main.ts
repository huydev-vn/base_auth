import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';

// Lỗi khởi động không bị nuốt: promise bị từ chối được trình duyệt báo như lỗi chưa xử lý (KTF-LOI-05).
void bootstrapApplication(AppComponent, appConfig);
