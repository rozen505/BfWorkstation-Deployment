import { FileTextOutlined, LaptopOutlined } from "@ant-design/icons";
import { Link } from "@umijs/max";
import { MenuProps } from "antd";

type MenuItem = Required<MenuProps>['items'][number];

const menuItems: MenuItem[] = [
  { label: <Link to="/slag-forecast">Прогноз шлака</Link>, icon: <LaptopOutlined />, key: 'slagForecast' },
  {
    label: <Link to="/CastIron">Чугун</Link>,
    icon: <FileTextOutlined />,
    key: 'castIron'
  },
  {
    label: <Link to="/Slag">Шлак</Link>,
    icon: <FileTextOutlined />,
    key: 'slag'
  },
  {
    label: <Link to="/Asu">АСУ ТП</Link>,
    icon: <FileTextOutlined />,
    key: 'asu'
  },
  {
    label: <Link to="/shihta">Шихта</Link>,
    icon: <FileTextOutlined />,
    key: 'shihta'
  },
  // {
  //     label: 'Справочники',
  //     key: 'reference',
  //     theme: 'light',
  //     children: [
  //         {
  //             label: <Link to="/reference/reviewMessageCategory">Категории ошибок</Link>,
  //             icon: <FileTextOutlined />,
  //             key: 'reviewMessageCategory'
  //         },
  //     ]
  // }
];

export { menuItems };
