import { useState, useEffect } from 'react'

function WeatherData() {
  const [apiData, setApiData] = useState([]);
  const [counter, setCounter] = useState<number>(0);
  const [showDiv, setShowDiv] = useState<boolean>(false);
  const [inputText,setInputText] =useState<string>('');
  const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;

  // Filter the data
  const filteredData = apiData.filter(item => {
    if (!inputText) return true;
    const search = inputText.toLowerCase();
    return JSON.stringify(item).toLowerCase().includes(search);
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>): void => {
    setInputText(e.target.value);
  }

  const handleCounter = () => {
    setCounter(counter + 1);
    fetch(`${apiBaseUrl}/weatherforecast`)
      .then(response => response.json())
      .then(data => {
        setApiData(data);
      })
      .catch(error => {
        setApiData([]);
      });
  }

  useEffect(() => {
     handleCounter();
  }, [showDiv]);

  return (
    <div>
      <h2>API Response from .NET Backend</h2>
      <textarea 
        value={JSON.stringify(inputText ? filteredData : apiData, null, 2)}
        readOnly
        rows={40}
        cols={20}
        style={{ fontFamily: 'monospace', width: '100%' }}
      />
      <button onClick={handleCounter}>Increase</button>
      Counter: {counter}      
      <br/><br/>
      <button onClick={() => setShowDiv(!showDiv)}>Toggle Div</button>
      {showDiv && <div>
        <input type="text" value={inputText} placeholder="Type here..." onChange={handleChange}/>
        <label>{inputText}</label>  
      </div>}
      
     
    </div>
  );
}

export default WeatherData;
