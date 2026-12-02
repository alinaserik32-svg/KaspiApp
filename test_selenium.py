from selenium import webdriver
from selenium.webdriver.chrome.options import Options

options = Options()
options.add_argument("--start-maximized")

driver = webdriver.Chrome(options=options)

driver.get("http://localhost:5000")

print("Браузер:", driver.title)
print("Мекенжай:", driver.current_url)
print("Бет ашылды:", driver.find_element("tag name", "body").text)

driver.quit()