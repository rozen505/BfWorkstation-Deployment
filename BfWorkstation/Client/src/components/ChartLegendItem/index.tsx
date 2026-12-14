import { Checkbox, Flex, message } from 'antd';
import { CheckboxChangeEvent } from 'antd/es/checkbox';
import Paragraph from 'antd/es/typography/Paragraph';
import { useState } from 'react';

export type ChartItemProps = {
  paramName: string;
  label?: string;
  setActiveChartParams: (data: string[]) => void;
  activeChartParams: React.MutableRefObject<string[]>;
};

export default ({
  paramName,
  label,
  setActiveChartParams,
  activeChartParams,
}: ChartItemProps) => {
  const [cbState, setCbState] = useState<boolean>(false);

  const CbChangeHandler = (e: CheckboxChangeEvent) => {
    const target = e.target;
    const activeParams = activeChartParams.current;

    if (target.checked && activeParams.length < 5) {
      setCbState(true);
      setActiveChartParams([...activeParams, paramName]);
    } else if (target.checked && activeParams.length >= 5) {
      message.warning(
        'Для одновременного просмотра доступны не более 5 параметров',
      );
      setCbState(false);
    } else {
      setActiveChartParams(activeParams.filter((x) => x !== paramName));
      setCbState(false);
    }
  };

  return (
    <>
      <Flex
        justify="space-between"
        style={{
          width: '100%',
          alignItems: 'center',
        }}
      >
        <Paragraph
          style={{ height: '100%', alignSelf: 'center', margin: '0' }}
        >{`${label ?? paramName}:`}</Paragraph>
        <Checkbox onChange={CbChangeHandler} checked={cbState} />
      </Flex>
    </>
  );
};
