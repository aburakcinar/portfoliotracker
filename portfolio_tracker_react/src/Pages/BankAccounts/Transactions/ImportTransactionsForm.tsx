import React, { useState, useRef } from "react";
import { useNavigate, useParams } from "react-router";
import { useBankAccount } from "../../../Hooks";
import {
    draftImportTransactionsFromFileApi,
    ImportTransactionsFromFileCommand
} from "../../../Api/Transaction.api";
import {
    importTransactionGroupsApi,
    ImportTransactionGroupsCommand,
    ImportTransactionGroupsResult
} from "../../../Api/BankTransactions.api";
import { Button } from "primereact/button";
import { ProgressSpinner } from "primereact/progressspinner";
import { IBankAccountTransactionGroupModel } from "../../../Api";
import { groupTranscationsByExecuteDate, IGroupedTransactions, TransactionGroupList } from "./TransactionGroupList";

export const ImportTransactionsForm: React.FC = () => {
    const navigate = useNavigate();
    const { id } = useParams<{ id: string }>();
    const bankAccount = useBankAccount(id);
    const [selectedFile, setSelectedFile] = useState<File | null>(null);
    const [fileName, setFileName] = useState<string>("");
    const [isLoading, setIsLoading] = useState<boolean>(false);
    const [isLoaded, setIsLoaded] = useState<boolean>(false);

    const [groupedDraftTransactions, setGroupedDraftTransactions] = useState<IGroupedTransactions[]>(() => {
        // const fakeData = require('./FakeData.json') as IBankAccountTransactionGroupModel[];
        // return groupByExecuteDate(fakeData);
        return [];
    });

    const fileInputRef = useRef<HTMLInputElement>(null);

    const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
        const files = event.target.files;
        if (files && files.length > 0) {
            setSelectedFile(files[0]);
            setFileName(files[0].name);
        }
    };

    const handleFileUpload = async () => {
        if (!selectedFile || !id) {
            return;
        }

        setIsLoading(true);

        try {
            const command: ImportTransactionsFromFileCommand = {
                bankAccountId: id,
                file: selectedFile
            };

            const result = await draftImportTransactionsFromFileApi(command);
            setGroupedDraftTransactions(groupTranscationsByExecuteDate(result));
            setIsLoaded(true);
        } catch (error) {
            console.error("Error importing transactions:", error);
           
            setIsLoaded(false);
        } finally {
            setIsLoading(false);
        }
    };

    const backHandler = () => {
        // Navigate back to the previous page
        //window.history.back();
        navigate(`/bankaccounts/${id}/transactions`);
        
    };

    const getSelectedDraftTransactionGroups = (): IBankAccountTransactionGroupModel[] => {
        return groupedDraftTransactions
            .flatMap(group => group.items)
            .filter(item => selectedItems.includes(item.id));
    };

    const handleImport = async (): Promise<void> => {
        if (!id) return;
        
        const selectedDrafts = getSelectedDraftTransactionGroups();
        if (selectedDrafts.length === 0) return;
        
        try {
            const command: ImportTransactionGroupsCommand = {
                bankAccountId: id,
                transactionGroups: selectedDrafts
            };
            
            const result = await importTransactionGroupsApi(command);
                        
            // Reset form if all transactions were imported successfully
            if (result.rejected === 0) {
                backHandler();
            } else {
                // Remove imported items from the list
                const remainingItems = groupedDraftTransactions.map(group => ({
                    ...group,
                    items: group.items.filter(item => result.rejectedReferences.includes(item.referenceNo))
                })).filter(group => group.items.length > 0);
                
                setGroupedDraftTransactions(remainingItems);
            }
        } catch (error) {
            console.error("Error importing transactions:", error);
        }
    };

    return (
        <div className="flex flex-col w-1/2 px-5">
            <h2 className="text-green pb-4 text-5xl">Transactions - Import</h2>

            {bankAccount && (
                <div className="flex flex-row">
                    <h3 className="grow-0 text-green pb-8 text-2xl">{bankAccount.name}</h3>
                    <div className="grow"></div>
                    <h3 className="grow-0 text-gray-500 pb-8 text-xl">{bankAccount.iban}</h3>
                </div>
            )}

            {!isLoaded && <div className="mb-6">
                <h3 className="text-xl mb-2">File Selection</h3>
                <div className="flex flex-col">
                    <div className="flex items-center">
                        {/* Hidden native file input */}
                        <input
                            id="transaction-file"
                            type="file"
                            ref={fileInputRef}
                            onChange={handleFileChange}
                            accept=".csv,.xlsx,.xls"
                            className="hidden"
                            aria-label="Transaction file"
                        />
                        {/* Visible clickable area showing only file name */}
                        <div
                            onClick={() => fileInputRef.current?.click()}
                            onKeyDown={(e) => { if (e.key === 'Enter' || e.key === ' ') fileInputRef.current?.click(); }}
                            role="button"
                            tabIndex={0}
                            className="h-12 w-full border border-green px-3 flex items-center cursor-pointer truncate"
                            aria-label="Choose file"
                            title={fileName || 'Select a file...'}
                        >
                            <span className="truncate">{fileName || 'Select a file...'}</span>
                        </div>

                        <Button
                            label="Upload"
                            onClick={handleFileUpload}
                            disabled={!selectedFile || isLoading}
                            className="h-12 w-24 border border-green"
                        />
                        <Button
                            label="Back"
                            onClick={backHandler}
                            className="h-12 w-24 border border-green"
                            disabled={isLoading}
                        />
                    </div>
                    <label
                        htmlFor="transaction-file"
                        className="my-2 text-xs ">Select a transaction file (.csv, .xlsx, .xls)</label>
                </div>
            </div>
            }

            {isLoading && (
                <div className="flex justify-center items-center my-4">
                    <ProgressSpinner style={{ width: '50px', height: '50px' }} />
                    <span className="ml-2">Processing file...</span>
                </div>
            )}

            <TransactionGroupList 
                groupedTransactions={groupedDraftTransactions}
                handleImport={handleImport}
                currencyCode={bankAccount?.currencyCode}
                localeCode={bankAccount?.localeCode}
                isSelectable={true}
            />

        </div>
    );
}
