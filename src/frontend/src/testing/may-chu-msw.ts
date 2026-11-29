import { setupServer } from 'msw/node';

/** Máy chủ MSW dùng chung cho mọi test; handler của từng khái niệm đăng ký trong test (KTF-TEST-01). */
export const mayChuMsw = setupServer();
