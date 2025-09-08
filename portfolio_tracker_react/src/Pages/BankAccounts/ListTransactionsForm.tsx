import React, { useEffect } from "react";
import { useAppDispatch, useAppSelector } from "../../Store/RootState";
import { DataTable } from "primereact/datatable";
import { Column } from "primereact/column";
import { IBankAccountTransactionGroupModel } from "../../Api/BankTransactions.api";
import { classNames } from "primereact/utils";
import { listBankAccountTransactions } from "../../Store/Transaction.slice";

export interface IListTransactionsFormProps {
  bankAccountId: string;
  currencyCode: string;
  currencySymbol: string;
}

export const ListTransactionsForm: React.FC<IListTransactionsFormProps> = (
  props
) => {
  const { bankAccountId } = props;

  const dispatch = useAppDispatch();
  const transactions = useAppSelector((x) =>
    x.transactions.bankTransactions.filter(
      (p) => p.bankAccountId === bankAccountId
    )
  );

  useEffect(() => {
    dispatch(listBankAccountTransactions(bankAccountId));
  }, []);

  const amountItemTemplate = (item: IBankAccountTransactionGroupModel) => {
    const divClassNames = classNames(
      { "text-emerald-500": item.transactions[0]?.price >= 0 },
      { "text-red-500": item.transactions[0]?.price < 0 }
    );

    return <span className={divClassNames}>{item.transactions[0]?.price.toFixed(2)}</span>;
  };

  const balanceItemTemplate = (item: IBankAccountTransactionGroupModel) => {
    const divClassNames = classNames(
      { "text-emerald-500": item.transactions[0]?.price >= 0 },
      { "text-red-500": item.transactions[0]?.price < 0 }
    );

    return <span className={divClassNames}>{item.transactions[0]?.price.toFixed(2)}</span>;
  };

  return (
    <DataTable value={transactions} className="" size="small">
      <Column
        field="operationDate"
        header="Date"
        body={(item: IBankAccountTransactionGroupModel) =>
          new Date(item.executeDate).toLocaleDateString("tr-TR", {
            day: "numeric",
            month: "numeric",
            year: "numeric",
          })
        }
        className="w-24"
      />
      <Column field="description" />
      <Column
        field="amount"
        header="Amount"
        body={amountItemTemplate}
        className="text-right w-24"
      />
      <Column
        field="balance"
        header="Balance"
        body={balanceItemTemplate}
        className="text-right w-24"
      />
    </DataTable>
  );
};
