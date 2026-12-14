import { defineConfig } from '@umijs/max';

export default defineConfig({
  hash: true,
  antd: {},
  access: {},
  model: {},
  locale: {
    default: 'ru-RU',
    antd: true
  },
  initialState: {},
  request: {},
  proxy: {
    '/api/': {
      target: 'http://127.0.0.1:5266/', // 'http://s07-developer:5266/',
      changeOrigin: true,
    }
  },
  routes: [
    { path: '/slag-forecast', component: './SlagForecast' },
    {
      path: '/',
      redirect: '/home',
    },
    {
      path: '/home',
      component: './Home',
    },
    {
      path: '/castiron',
      component: './CastIron'
    },
    {
      path: '/slag',
      component: './Slag'
    },
    {
      path: '/asu',
      component: './ASU'
    },
    {
      path: '/shihta',
      component: './shihta'
    },
        {
      path: '/balances',
      component: './Balances'
    }

  ],
  npmClient: 'npm',
});

