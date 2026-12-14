import { PageContainer, ProCard, ProList } from '@ant-design/pro-components';
import { history } from '@umijs/max';
import { Button, Flex, Image } from 'antd';
import Paragraph from 'antd/es/typography/Paragraph';
import Title from 'antd/es/typography/Title';
import { PathRecord } from 'typings';
import './index.less';
import LayoutDefault from '@/layouts/LayoutDefault';

const paths: PathRecord[] = [
  { title: 'Прогноз шлака', path: '/slag-forecast', description: 'Прогноз и лабораторный состав по выпускам, управление перестройкой модели' },
  {
    title: 'Чугун',
    path: '/CastIron',
    description: 'Просмотр данных по химичесому составу чугуна',
  },
  {
    title: 'Шлак',
    path: '/Slag',
    description: 'Просмотр данных по химичесому составу шлака',
  },
  {
    title: 'АСУ ТП',
    path: '/Asu',
    description: 'Просмотр показателей параметров по АСУ ТП',
  },
  {
    title: 'Балансы',
    path: '/balances',
    description: 'Расчет балансов составных элементов чугуна',
  }
];

export default () => {
  return (
    <LayoutDefault>
          <PageContainer title="Главная">
              <Paragraph>
                  Проверка автоматического развёртывания через GitHub Actions успешно выполнена.
              </Paragraph>
        <ProCard>
          <ProList<PathRecord>
            dataSource={paths}
            split={true}
            showActions="hover"
            renderItem={(item, index) => {
              return (
                <>
                  <Flex
                    className="paths-list-item"
                    justify="space-between"
                    align="center"
                    onClick={() => history.push(item.path)}
                  >
                    <Flex vertical justify="space-between">
                      <Title level={5}>{item.title}</Title>
                      <Paragraph>{item.description}</Paragraph>
                    </Flex>
                  </Flex>
                </>
              );
            }}
          />
        </ProCard>
      </PageContainer>
    </LayoutDefault>
  )
}
