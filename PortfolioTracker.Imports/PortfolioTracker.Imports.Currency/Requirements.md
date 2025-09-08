
# Summary

This application imports currency exchange rates from the Eurepan Cenral Bank (ECB) xml files and stores them in an influx database.

# Technical Details

- Application will be a console application.
- Application will use the .NET 8.0 framework.
- Application will use the InfluxDB 2.0 client library to connect to the InfluxDB database.
- There will be data folder and xml files will be stored there.
- Application will use the System.Xml library to parse the ECB xml files.
- Application will use the System.IO library to write the parsed data to the InfluxDB database.
- Database address is https://database.narayan.home:8086.
- Database token will be stored as user secret.
- Bucket name will be "currency".
- Organization name will be "narayan".

## Parsing 

- ECB xml files are very big xml files so it should be parsed with streaming.
- ECB xml files are in the data folder.
- ECB xml files are named like this: eurofxref-sdmx.xml
- Currency rates should be parsed from the xml file with below order;
  - Main xml element is "DataSet" 
  - "DataSet" has "Series" element
  - "Series" has CURRENCY attribute which is source currency code
  - "Series" has CURRENCY_DENOM attribute which is base currency code
  - "Series" has "Obs" element 
  - "Obs" has TIME_PERIOD and OBS_VALUE attributes 
  - TIME_PERIOD attribute is the date of the currency rate
  - OBS_VALUE attribute is the currency rate
- When each element parsed, it should be stored in the InfluxDB database.
