import React, { useEffect, useState } from "react";
import { useParams } from "react-router";
import { IBankAccountTransactionGroupModel, listBankAccountTransactionsApi, getBankAccountTotalCreditApi } from "../../../Api";
import { useBankAccount } from "../../../Hooks";
import { AddTransactionMenu } from "./AddTransactionMenu";
import { groupTranscationsByExecuteDate, TransactionGroupList } from "./TransactionGroupList";
import { BalanceCard } from "../../../Controls/BalanceCard";

export const TransactionListPage: React.FC = () => {
    const { id } = useParams();
    const [transactions, setTransactions] = useState<IBankAccountTransactionGroupModel[]>([]);
    const [totalBalance, setTotalBalance] = useState<number>(0);

    const bankAccount = useBankAccount(id);

    useEffect(() => {
        if (id) {
            // Fetch transactions
            listBankAccountTransactionsApi(id)
                .then((data) => {
                    setTransactions(data);
                })
                .catch((error) => {
                    console.error("Error fetching transactions:", error);
                });
            
            // Fetch total balance
            getBankAccountTotalCreditApi(id)
                .then((balance) => {
                    setTotalBalance(balance);
                })
                .catch((error) => {
                    console.error("Error fetching balance:", error);
                });
        }
    }, [id]);

    if (!bankAccount) {
        return null;
    }

    return (
        <div className="flex flex-col w-1/2 px-5">
            <h2 className="text-green pb-8 text-5xl">Transactions</h2>

            <div className="flex flex-row justify-between items-center mb-6">
                <div>
                    <h3 className="text-green text-2xl">{bankAccount.name}</h3>
                    <p className="text-gray-500 text-sm mt-1">{bankAccount.iban}</p>
                </div>
                <div className="w-64">
                    <BalanceCard 
                        balance={totalBalance} 
                        currencyCode={bankAccount.currencyCode} 
                    />
                </div>
            </div>

            <AddTransactionMenu bankAccountId={bankAccount.id} currencyCode={bankAccount.currencyCode} />

            <TransactionGroupList 
                groupedTransactions={groupTranscationsByExecuteDate(transactions)}
                handleImport={() => {}}
                currencyCode={bankAccount.currencyCode}
                localeCode={bankAccount.localeCode}
                isSelectable={false}
            />
        </div>
    );
};
