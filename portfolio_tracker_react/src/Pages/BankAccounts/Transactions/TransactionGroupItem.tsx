
import React from "react";
import { IBankAccountTransactionGroupModel, InOut } from "../../../Api";
import useCurrencySymbol from "../../../Hooks/useCurrencySymbol";
import classNames from "classnames";

export interface ITransactionGroupItemProps {
    item: IBankAccountTransactionGroupModel;
    currencyCode: string;
    localeCode: string;
    isSelectable: boolean;
    isChecked?: boolean;
    onCheckboxChange?: (isChecked: boolean) => void;
}

export const TransactionGroupItem: React.FC<ITransactionGroupItemProps> = (props) => {
    const { item, currencyCode, isChecked, onCheckboxChange, isSelectable } = props;

    const curr = useCurrencySymbol(currencyCode);

    const calculateTotal = () => {

        const multiplier = (inOut: InOut) => inOut === InOut.In ? 1 : -1;

        const total = item
            .transactions
            .reduce((total, transaction) =>  total + multiplier(transaction.inOut) * transaction.quantity * transaction.price, 0);

        return Math.floor(total * 100) / 100;
    };

    const sum = calculateTotal();

    const sumClasses = classNames("w-[100px] p-4 text-right", {
        "text-green": sum > 0,
        "text-red-500": sum < 0
    });

    const containerClasses = classNames("flex  h-14 my-2", {
        "bg-green/30": isChecked ?? false ,
        "bg-highlight": !(isChecked ?? false) 
    });

    const getActionName = () => {
        const result = item.actionTypeName === '' ? item.actionTypeCode : item.actionTypeName;

        return result.toLowerCase().replace(/_/g, ' ');
    };

    return (
        <div
            role="transcation-group-item"
            className={containerClasses} onClick={() => onCheckboxChange?.(!(isChecked ?? false))}>
            {isSelectable && <input type="checkbox" className="m-3 grow-0" checked={isChecked ?? false} onChange={(e) => onCheckboxChange?.(e.target.checked)} />}
            <div className="grow-0 w-[200px] p-4 capitalize">{getActionName()}</div>
            <div className="grow p-4">{item.description}</div>
            <div className={sumClasses}>{sum} {curr}</div>
        </div>
    );
}
