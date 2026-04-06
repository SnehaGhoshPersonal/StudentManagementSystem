import 'zone.js';
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { provideHttpClient } from '@angular/common/http';

const routes = [];

bootstrapApplication(App, {
  providers: [
    provideHttpClient()
  ]
});