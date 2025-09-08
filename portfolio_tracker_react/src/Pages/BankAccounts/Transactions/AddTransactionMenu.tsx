import React from "react";
import { Button } from "primereact/button";
import { useNavigate } from "react-router";


export interface IAddTransactionMenuProps {
    bankAccountId: string;
    currencyCode: string;
}

export const AddTransactionMenu: React.FC<IAddTransactionMenuProps> = (props) => {

    const { bankAccountId } = props;
    const navigate = useNavigate();

    const goToImportForm = () => {
        navigate(`/bankaccounts/${bankAccountId}/transactions/import`);
    }

    return <div className="flex justify-end">
        <Button className="border border-r-1 border-r-black" label="Import" onClick={goToImportForm} />
    </div>
};
