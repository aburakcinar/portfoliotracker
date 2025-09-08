
import React, { useState } from "react";
import { Button } from "primereact/button";
import classNames from "classnames";
import { TransactionGroupItem } from "./TransactionGroupItem";
import { IBankAccountTransactionGroupModel } from "../../../Api";

export interface IGroupedTransactions {
    date: string;
    items: IBankAccountTransactionGroupModel[];
}

export interface ITransactionGroupListProps {
    groupedTransactions: IGroupedTransactions[];
    handleImport: () => void;
    currencyCode?: string;
    localeCode?: string;
    isSelectable: boolean;
}

export const groupTranscationsByExecuteDate = (transactions: IBankAccountTransactionGroupModel[]): IGroupedTransactions[] => {
    const groups: { [date: string]: IBankAccountTransactionGroupModel[] } = {};
    transactions.forEach((tx) => {
        const date = new Date(tx.executeDate).toISOString().split('T')[0]; // YYYY-MM-DD
        if (!groups[date]) groups[date] = [];
        groups[date].push(tx);
    });
    return Object.entries(groups)
        .sort(([a], [b]) => new Date(b).getTime() - new Date(a).getTime()) // latest date first
        .map(([date, items]) => ({ date, items }));
};

export const TransactionGroupList: React.FC<ITransactionGroupListProps> = (props) => {

    const {
        groupedTransactions,
        handleImport,
        currencyCode,
        localeCode,
        isSelectable
    } = props;
    const [isAllChecked, setIsAllChecked] = useState<boolean>(false);
    const [selectedItems, setSelectedItems] = useState<string[]>([]);

    const handleAllCheckboxChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setIsAllChecked(e.target.checked);
        setSelectedItems(e.target.checked ? groupedTransactions
            .flatMap(item => item.items.map(tx => tx.id)) : []);
    };


    const formatDate = (value: Date) => {
        return new Date(value).toLocaleDateString("en-GB");
    };

    return (
        <div className="flex flex-col w-full">

            {isSelectable && groupedTransactions.length > 0 && <div className="flex items-start">
                <input type="checkbox" className="m-3 grow-0" onChange={handleAllCheckboxChange} checked={isAllChecked} />
                <div className="grow m-3 text-sm"> Select All</div>
                <Button
                    label="Import"
                    onClick={handleImport}
                    disabled={selectedItems.length === 0}
                    className={classNames("h-12 w-24 bg-green dark:bg-green", {
                        "bg-gray-600 dark:bg-gray-600": groupedTransactions.length === 0
                    })}
                />
            </div>}

            {
                groupedTransactions.map((item: IGroupedTransactions) => (
                    <div key={item.date}>
                        <h3 className="my-2 text-lg">{formatDate(new Date(item.date))}</h3>
                        {
                            item.items.map((item: IBankAccountTransactionGroupModel) => (
                                <TransactionGroupItem
                                    key={item.id}
                                    item={item}
                                    currencyCode={currencyCode || "USD"}
                                    localeCode={localeCode || "en-US"}
                                    isChecked={selectedItems.includes(item.id)}
                                    isSelectable={isSelectable}
                                    onCheckboxChange={(isChecked) => {
                                        if (isChecked) {
                                            setSelectedItems([...selectedItems, item.id]);
                                        } else {
                                            setSelectedItems(selectedItems.filter((id) => id !== item.id));
                                        }
                                    }}
                                />
                            ))
                        }
                    </div>
                ))
            }

        </div>
    );
}
