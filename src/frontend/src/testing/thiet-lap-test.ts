import { provideZonelessChangeDetection } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { mayChuMsw } from './may-chu-msw';

beforeAll(() => mayChuMsw.listen({ onUnhandledFrame: 'error' }));

beforeEach(() => {
  TestBed.configureTestingModule({ providers: [provideZonelessChangeDetection()] });
});

afterEach(() => mayChuMsw.resetHandlers());

afterAll(() => mayChuMsw.close());
