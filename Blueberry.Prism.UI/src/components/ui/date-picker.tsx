'use client';

import { Button } from '@/components/ui/button';
import { Calendar } from '@/components/ui/calendar';
import {
    Popover,
    PopoverContent,
    PopoverTrigger,
} from '@/components/ui/popover';
import { cn } from '@/lib/utils';
import { CalendarDaysIcon } from '@heroicons/react/20/solid';
import { format } from 'date-fns';
import * as React from 'react';
import { useEffect } from 'react';

interface Props {
    initialDate?: Date;
    setSelectedDate?: (date: Date) => void;
}

export const DatePicker = ({ initialDate, setSelectedDate }: Props) => {
    const [date, setDate] = React.useState<Date>();

    useEffect(() => {
        if (setSelectedDate && date) setSelectedDate(date);
    }, [date]);

    useEffect(() => {
        if (initialDate) setDate(initialDate);
    }, [initialDate]);

    return (
        <Popover modal>
            <PopoverTrigger asChild>
                <Button
                    variant={'outline'}
                    className={cn(
                        'w-full justify-start text-left font-normal',
                        !date && 'text-muted-foreground border border-red-500'
                    )}
                >
                    <CalendarDaysIcon className="mr-2 h-4 w-4" />
                    {date ? format(date, 'PPP') : <span>Pick a date</span>}
                </Button>
            </PopoverTrigger>
            <PopoverContent className="w-auto p-0" align="start">
                <Calendar
                    mode="single"
                    selected={date}
                    onSelect={setDate}
                    initialFocus
                />
            </PopoverContent>
        </Popover>
    );
};
