"use client";

import { useRef, useState } from "react";
import { Spinner } from "./Spinner";
import {
	Command,
	CommandEmpty,
	CommandGroup,
	CommandInput,
	CommandItem,
	CommandList,
} from "./ui/command";

interface SearchInputProps {
	name: string;
	placeholder?: string;
	filteredItems: SearchItem[] | undefined;
	onInputChange?: (value: string) => void;
	onInputBlur?: (arg?: any | undefined) => void;
	onSelect?: (key: string) => void;
	setKeyAsValue?: boolean | null;
	emptyResultText?: string | null;
	nativeSearch?: boolean | false;
	isLoading?: boolean;
}

interface SearchItem {
	key: string;
	value: string | React.ReactNode;
}

export const SearchInput = (props: SearchInputProps) => {
	const {
		name,
		placeholder,
		emptyResultText = "No results found.",
		filteredItems,
		onInputChange,
		onInputBlur,
		onSelect,
		setKeyAsValue = false,
		nativeSearch = false,
		isLoading,
	} = props;
	const inputRef = useRef<HTMLInputElement>(null);
	const [search, setSearch] = useState("");
	const [selectedValue, setSelectedValue] = useState<string>("");
	const [isListVisible, setIsListVisible] = useState(false);

	const [localSearchItems, setLocalSearchItems] = useState(filteredItems);

	const handleNativeSearch = (value: string) => {
		const ss = filteredItems?.filter((e) =>
			(e?.value as string)
				?.toLocaleLowerCase()
				?.includes(value?.toLocaleLowerCase())
		);

		if (value !== "") {
			setLocalSearchItems(ss);
		} else {
			setLocalSearchItems(filteredItems);
		}
	};
	const [isInputFocused, setIsInputFocused] = useState<boolean | undefined>(
		undefined
	);

	const handleValueChange = (value: string) => {
		setSearch(value);
		setIsListVisible(true);
		onInputChange && onInputChange(value);

		if (nativeSearch) {
			handleNativeSearch(value);
		}
	};

	const handleSelect = (item: SearchItem) => {
		setSelectedValue(item.value?.toString() ?? "");
		setSearch(item.value?.toString() ?? "");
		if (onSelect) {
			onSelect(setKeyAsValue ? item.key : item.value?.toString() ?? "");
		}
		setTimeout(() => {
			inputRef?.current?.blur();
		}, 0);
	};

	const handleBlur = (name: string, value: any) => {
		const match = filteredItems?.find((item) => item.value === search);
		if (search.length > 0 && match) {
			handleSelect(match);
		}

		const target: EventTarget & HTMLInputElement = {
			name,
			value,
		} as HTMLInputElement;

		const focusEvent = {
			target,
		} as React.FocusEvent<HTMLInputElement>;

		setIsListVisible(false);
		if (onInputBlur) onInputBlur(focusEvent);
	};

	const findSelectedItem = () => {
		const selectedElement = document.querySelector('[data-selected="true"]');
		let item = undefined;
		if (selectedElement) {
			if (nativeSearch)
				item = localSearchItems?.find(
					(item) => item.value === selectedElement.textContent
				);
			else
				item = filteredItems?.find(
					(item) => item.value === selectedElement.textContent
				);

			if (item) {
				handleSelect(item);
			}
		}
	};

	const handleKeyDown = (e: React.KeyboardEvent<HTMLDivElement>) => {
		if (e.key === "Enter") {
			findSelectedItem();
		}
	};

	const shouldDisplayEmptyState = () => {
		return (
			(filteredItems && filteredItems.length === 0) ||
			(nativeSearch && localSearchItems?.length === 0)
		);
	};

	const getItemsToDisplay = () => {
		return nativeSearch ? localSearchItems : filteredItems;
	};

	return (
		<div className="relative w-full mt-2">
			<Command
				className={`w-full rounded-lg border ${
					isInputFocused ? "ring-primary ring-1" : ""
				}`}
				onKeyDown={handleKeyDown}
				loop
			>
				<CommandInput
					ref={inputRef}
					onFocus={() => {
						setIsInputFocused(true);
						handleValueChange(search ?? "");
					}}
					onBlur={() => {
						!isLoading && handleBlur(name, selectedValue);

						setIsInputFocused(false);
					}}
					value={search}
					placeholder={placeholder}
					onValueChange={(value: string) => {
						!isLoading && handleValueChange(value);
					}}
					className="w-full"
				/>
				{isLoading && (
					<div className="w-full flex flex-row justify-center p-5">
						<Spinner />
					</div>
				)}
				{isListVisible && !isLoading && (
					<div className="absolute z-10 w-full bg-white border border-t-0 rounded-b-lg shadow-lg mt-10">
						<CommandList>
							{shouldDisplayEmptyState() ? (
								<CommandEmpty>{emptyResultText}</CommandEmpty>
							) : (
								<CommandGroup>
									{getItemsToDisplay()?.map((item) => (
										<CommandItem
											key={item.key}
											value={item.value?.toString()}
											onMouseDown={() => handleSelect(item)}
										>
											{item.value}
										</CommandItem>
									))}
								</CommandGroup>
							)}
						</CommandList>
					</div>
				)}
			</Command>
			<input type="hidden" name={name} value={selectedValue} />
		</div>
	);
};
