import { useState } from "react";

type UnitMode = 'kg' | 'percent';

export default () => {
    const [unitMode, setUnitMode] = useState<UnitMode>('kg');

    return {
        unitMode,
        setUnitMode
    }
}