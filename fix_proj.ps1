$p = 'Calculator\Calculator.csproj';
$cnt = [System.IO.File]::ReadAllText($p);
$cnt = $cnt.Replace('<Compile Include="Program.cs" />', '<Compile Include="Program.cs" /><Compile Include="View\Form1.cs"><SubType>Form</SubType></Compile><Compile Include="View\Form1.Designer.cs"><DependentUpon>Form1.cs</DependentUpon></Compile>');
$cnt = $cnt.Replace('<EmbeddedResource Include="Properties\Resources.resx">', '<EmbeddedResource Include="View\Form1.resx"><DependentUpon>Form1.cs</DependentUpon></EmbeddedResource><EmbeddedResource Include="Properties\Resources.resx">');
[System.IO.File]::WriteAllText($p, $cnt);
Write-Host "Fixed project file.";