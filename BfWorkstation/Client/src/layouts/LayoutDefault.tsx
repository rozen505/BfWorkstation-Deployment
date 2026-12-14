import { menuItems } from '@/constants/Menu';
import './index.less';

import { FileTextOutlined, LaptopOutlined, UserOutlined } from '@ant-design/icons';
import { Access, Navigate, useAccess, useModel } from '@umijs/max';
import { ConfigProvider, Layout, Menu, MenuProps } from 'antd';
import { Link } from 'umi';

const { Header, Content, Footer } = Layout;

export default (props: any) => {
  const { initialState, setInitialState, refresh } = useModel("@@initialState");

  return (
    <>
        <ConfigProvider
          theme={{
            components: {
              Form: {
                itemMarginBottom: 12
              }
            }
          }}
        >
          <Layout className="layout">
            <Header style={{ display: 'flex', alignItems: 'center' }}>
              <div className="logo" />
              <Menu
                style={{ flexGrow: 1, minWidth: 0 }}
                theme="dark"
                mode="horizontal"
                defaultSelectedKeys={['2']}
                items={menuItems}
              />
            </Header>
            <Content style={{ padding: '0 50px' }}>
              <div className="site-layout-content" style={{ background: '#f5f5f5', paddingTop: '20px' }}>
                {props.children}
                {/*<Outlet />*/}
              </div>
            </Content>
            <Footer style={{ textAlign: 'center' }}>© {(new Date().getFullYear())} Кафедра ТИМ УрФУ</Footer>
          </Layout>
        </ConfigProvider>
    </>
  );
}
