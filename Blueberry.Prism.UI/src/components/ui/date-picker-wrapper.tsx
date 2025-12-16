'use client';

import { formatDateToString } from '@/lib/utils';
import * as React from 'react';
import { useEffect } from 'react';
import { DatePicker } from './date-picker';

interface Props {
    name: string;
    dateInput: string | null;
}

export const DatePickerWrapper = ({ name, dateInput }: Props) => {
    const [selectedDate, setSelectedDate] = React.useState<Date>();

    useEffect(() => {
        if (dateInput) {
            setSelectedDate(new Date(dateInput));
        }
    }, [dateInput]);

    return (
        <>
            <DatePicker
                setSelectedDate={setSelectedDate}
                initialDate={selectedDate}
            />
            {selectedDate && (
                <input
                    type="hidden"
                    name={name}
                    value={formatDateToString(selectedDate)}
                />
            )}
        </>
    );
};
