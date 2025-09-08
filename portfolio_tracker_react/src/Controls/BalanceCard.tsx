import React from "react";
import classNames from "classnames";

interface IBalanceCardProps {
  balance: number;
  currencyCode: string;
  className?: string;
}

export const BalanceCard: React.FC<IBalanceCardProps> = (props) => {
  const { balance, currencyCode, className } = props;

  // Format the balance with 2 decimal places
  const formattedBalance = balance.toFixed(2);
  
  // Split the balance into integer and decimal parts for styling
  const [integerPart, decimalPart] = formattedBalance.split('.');

  return (
    <div className={classNames("bg-gray-800 rounded-lg p-5 shadow-lg border border-gray-700", className)}>
      <div className="flex flex-col">
        <span className="text-sm text-gray-400 mb-2 font-medium">Total Balance</span>
        <div className="flex items-baseline">
          <span className="text-3xl font-bold text-green">{integerPart}</span>
          <span className="text-xl font-medium text-green">.{decimalPart}</span>
          <span className="ml-2 text-sm text-gray-400 font-medium">{currencyCode}</span>
        </div>
      </div>
    </div>
  );
};
