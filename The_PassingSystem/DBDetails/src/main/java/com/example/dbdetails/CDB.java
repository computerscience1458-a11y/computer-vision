package com.example.dbdetails;

import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.Bundle;
import android.media.Image;
import android.util.Base64;
import android.widget.ArrayAdapter;
import android.widget.GridView;
import android.widget.ListAdapter;
import android.widget.ListView;
import android.widget.Spinner;
import android.widget.SpinnerAdapter;
import android.widget.Toast;

import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.HashMap;
import java.util.List;

import java.sql.Connection;
import java.sql.Driver;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Statement;
import java.sql.Timestamp;
import java.time.DateTimeException;
import java.util.ArrayList;
import java.util.Locale;
import java.util.Map;

import javax.sql.StatementEvent;

import static java.lang.Integer.parseInt;

public class CDB {
    private static final String ip="10.0.2.2";
    private static final String port ="1435";
    private static final String DBN="TheTrafficDataBase";
    private static final String username="Asalah";
    private static final String password="123456";
    private static final String CLASS="net.sourceforge.jtds.jdbc.Driver";
    private static final String url="jdbc:jtds:sqlserver://"+ip+":"+port+";databaseName="+DBN;

    private Connection connection=null;

    public static int D_Id=0,p=0;
    SimpleDateFormat sdf=new SimpleDateFormat("yyyy-MM-dd HH:mm:ss", Locale.getDefault());
    String currentDT=sdf.format(new Date());
    public boolean Login(String U,String P,String Prov) {

        boolean isSuccess=false;

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                
                String query = "SELECT UserName,Password FROM LoginData WHERE UserName=? AND Password=? AND DeviceType=N'لرجل المرور(للنظام المروري)' AND Device_Stop=0 AND IsDeleted=0";
                PreparedStatement pstmt = connection.prepareStatement(query);
                pstmt.setString(1, U);
                pstmt.setString(2, P);
                ResultSet resultSet = pstmt.executeQuery();
                boolean userValid = false;
                while (resultSet.next()) {
                    userValid = true;
                }

                if (userValid) {
                    String deviceQuery = "SELECT Device_Id FROM LoginData WHERE UserName=? AND Password=?";
                    PreparedStatement devStmt = connection.prepareStatement(deviceQuery);
                    devStmt.setString(1, U);
                    devStmt.setString(2, P);
                    ResultSet rs1 = devStmt.executeQuery();
                    while (rs1.next()) {
                        D_Id = parseInt(rs1.getString("Device_Id"));
                    }

                    String provQuery = "SELECT Province_Id FROM Province WHERE ProvinceName=?";
                    PreparedStatement provStmt = connection.prepareStatement(provQuery);
                    provStmt.setString(1, Prov);
                    ResultSet rs2 = provStmt.executeQuery();
                    while (rs2.next()) {
                        p = parseInt(rs2.getString("Province_Id"));
                    }

                    String insertLogin = "INSERT INTO Login1(InputUserName,InputPassword,Province_Id,Device_Id,LoginDateTime) VALUES(?,?,?,?,?)";
                    PreparedStatement insertStmt = connection.prepareStatement(insertLogin);
                    insertStmt.setString(1, U);
                    insertStmt.setString(2, P);
                    insertStmt.setInt(3, p);
                    insertStmt.setInt(4, D_Id);
                    insertStmt.setTimestamp(5, new Timestamp(System.currentTimeMillis()));
                    int rows = insertStmt.executeUpdate();
                    isSuccess = rows > 0;
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return isSuccess;
    }

    public boolean InsertViolation(int VehicleNO , String ViolationNo , String VDateTime,String VPlace,String PrNo)
    {
        boolean result=false;

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null)
            {
                String violationQuery = "SELECT Violation_Id FROM Violation WHERE Violation=?";
                PreparedStatement vStmt = connection.prepareStatement(violationQuery);
                vStmt.setString(1, ViolationNo);
                ResultSet rs = vStmt.executeQuery();
                int violationId = 0;
                while (rs.next()) {
                    violationId = parseInt(rs.getString("Violation_Id"));
                }

                String provinceQuery = "SELECT Province_Id FROM Province WHERE ProvinceName=?";
                PreparedStatement pStmt = connection.prepareStatement(provinceQuery);
                pStmt.setString(1, PrNo);
                ResultSet rs1 = pStmt.executeQuery();
                int provinceId = 0;
                while (rs1.next()) {
                    provinceId = parseInt(rs1.getString("Province_Id"));
                }

                String insertViolation = "INSERT INTO VehicleViolation (Vehicle_Id,Violation_Id,ViolationDateTime,ViolationPlace,Province_Id,Device_Id,Violation_Stop) VALUES(?,?,?,?,?,?,0)";
                PreparedStatement insertStmt = connection.prepareStatement(insertViolation);
                insertStmt.setInt(1, VehicleNO);
                insertStmt.setInt(2, violationId);
                insertStmt.setString(3, VDateTime);
                insertStmt.setString(4, VPlace);
                insertStmt.setInt(5, provinceId);
                insertStmt.setInt(6, D_Id);
                int rows = insertStmt.executeUpdate();
                result = rows > 0;

                if(result) {
                    String maxQuery = "SELECT MAX(VehicleViolation_Id) FROM VehicleViolation";
                    PreparedStatement maxStmt = connection.prepareStatement(maxQuery);
                    ResultSet rs2 = maxStmt.executeQuery();
                    int un = 0;
                    if (rs2.next()) {
                        un = rs2.getInt(1);
                    }

                    String insertLog = "INSERT INTO Log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) VALUES(?,?,?,?,?)";
                    PreparedStatement logStmt = connection.prepareStatement(insertLog);
                    logStmt.setInt(1, D_Id);
                    logStmt.setInt(2, un);
                    logStmt.setString(3, "VehicleViolation");
                    logStmt.setInt(4, p);
                    logStmt.setTimestamp(5, new Timestamp(System.currentTimeMillis()));
                    logStmt.executeUpdate();
                }
            }

        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return result;
    }
    public static int u=0;
    public String unique;
    int un,Violation_Id,Province_Id,AccidentType_Id;
    public boolean InsertAccident(String AccDT , String AccTypeNo , String AccPlace,String AccProvinc,String AccNote )
    {
        boolean result=false;

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null)
            {
                String accTypeQuery = "SELECT AccidentType_Id FROM AccidentType WHERE AccidentType=?";
                PreparedStatement accTypeStmt = connection.prepareStatement(accTypeQuery);
                accTypeStmt.setString(1, AccTypeNo);
                ResultSet rs = accTypeStmt.executeQuery();
                int accidentTypeId = 0;
                while (rs.next()) {
                    accidentTypeId = parseInt(rs.getString("AccidentType_Id"));
                }

                String provinceQuery = "SELECT Province_Id FROM Province WHERE ProvinceName=?";
                PreparedStatement pStmt = connection.prepareStatement(provinceQuery);
                pStmt.setString(1, AccProvinc);
                ResultSet rs1 = pStmt.executeQuery();
                int provinceId = 0;
                while (rs1.next()) {
                    provinceId = parseInt(rs1.getString("Province_Id"));
                }

                String insertAccident = "INSERT INTO Accident (AccidentDateTime,AccidentType_Id,AccidentPlace,Province_Id,Device_Id,Notices) VALUES(?,?,?,?,?,?)";
                PreparedStatement insertStmt = connection.prepareStatement(insertAccident);
                insertStmt.setString(1, AccDT);
                insertStmt.setInt(2, accidentTypeId);
                insertStmt.setString(3, AccPlace);
                insertStmt.setInt(4, provinceId);
                insertStmt.setInt(5, D_Id);
                insertStmt.setString(6, AccNote);
                int rows = insertStmt.executeUpdate();
                result = rows > 0;

                if(result) {
                    String maxQuery = "SELECT MAX(Accident_Id) FROM Accident";
                    PreparedStatement maxStmt = connection.prepareStatement(maxQuery);
                    ResultSet rs2 = maxStmt.executeQuery();
                    if (rs2.next()) {
                        u = rs2.getInt(1);
                    }

                    String insertLog = "INSERT INTO Log (Device_Id,CreatedRecord,TableName,Province_Id,LogDateTime) VALUES(?,?,?,?,?)";
                    PreparedStatement logStmt = connection.prepareStatement(insertLog);
                    logStmt.setInt(1, D_Id);
                    logStmt.setInt(2, u);
                    logStmt.setString(3, "Accident");
                    logStmt.setInt(4, p);
                    logStmt.setTimestamp(5, new Timestamp(System.currentTimeMillis()));
                    logStmt.executeUpdate();
                }

            }

        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return result;
    }
    public boolean InsertDamagedVehicle( int VehicleNo  , String DamagedSize,String Notice)
    {
        boolean result=false;

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null)
            {
                String insertDamaged = "INSERT INTO DamagedVehicle (Accident_Id,Vehicle_Id,DamagedSize,Notice) VALUES(?,?,?,?)";
                PreparedStatement pstmt = connection.prepareStatement(insertDamaged);
                pstmt.setInt(1, u);
                pstmt.setInt(2, VehicleNo);
                pstmt.setString(3, DamagedSize);
                pstmt.setString(4, Notice);
                int rows = pstmt.executeUpdate();
                result = rows > 0;
            }

        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return result;
    }

    public boolean InsertDamagedPeople( String DName , String HealthyState,int Phone,String Address,String Notice )
    {
        boolean result=false;

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null)
            {
                String insertPeople = "INSERT INTO DamagedPeople (Accident_Id,DamagedName,HealthyState,Phone,Address,Notice) VALUES(?,?,?,?,?,?)";
                PreparedStatement pstmt = connection.prepareStatement(insertPeople);
                pstmt.setInt(1, u);
                pstmt.setString(2, DName);
                pstmt.setString(3, HealthyState);
                pstmt.setInt(4, Phone);
                pstmt.setString(5, Address);
                pstmt.setString(6, Notice);
                int rows = pstmt.executeUpdate();
                result = rows > 0;
            }

        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return result;
    }

    public List<Map<String,String>> selectVehicleData(int key) {
        List<Map<String, String>> data = new ArrayList<Map<String, String>>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                String query = "SELECT VehicleType,VehicleManufactureType,VehicleName,VehiclePaintingType,VehicleColor,PassableLicenseType,PassableLicenseReleasingDate,PassableLicenseRefrshDate,LicenseValidityType,VehicleOwnerName,DriverLicense_Id,ProvinceName,Vehicle_Stop FROM Vehicle,VehicleOwner,VehiclePainting,PassableLicenseType,Province WHERE Vehicle.VehicleOwner_Id=VehicleOwner.VehicleOwner_Id AND Vehicle.VehiclePainting_Id=VehiclePainting.VehiclePainting_Id AND Vehicle.PassableLicenseType_Id=PassableLicenseType.PassableLicenseType_Id AND VehicleOwner.Province_Id=Province.Province_Id AND Vehicle_Id=?";
                PreparedStatement pstmt = connection.prepareStatement(query);
                pstmt.setInt(1, key);
                ResultSet resultSet = pstmt.executeQuery();
                while (resultSet.next()){
                    Map<String,String> datanum=new HashMap<String,String>();
                    datanum.put("Type",resultSet.getString("VehicleType"));
                    datanum.put("ManufactureType",resultSet.getString("VehicleManufactureType"));
                    datanum.put("Name",resultSet.getString("VehicleName"));
                    datanum.put("PaintingType",resultSet.getString("VehiclePaintingType"));
                    datanum.put("Color",resultSet.getString("VehicleColor"));
                    datanum.put("PassableLicenseType",resultSet.getString("PassableLicenseType"));
                    datanum.put("ReleasingPassableLicense",resultSet.getString("PassableLicenseReleasingDate"));
                    datanum.put("RefreshPassableLicense",resultSet.getString("PassableLicenseRefrshDate"));
                    datanum.put("LicenseValidityType",resultSet.getString("LicenseValidityType"));
                    datanum.put("OwnerName",resultSet.getString("VehicleOwnerName"));
                    datanum.put("DriverLicense_Id",resultSet.getString("DriverLicense_Id"));
                    datanum.put("ProvinceName",resultSet.getString("ProvinceName"));
                    datanum.put("Vehicle_Stop",resultSet.getString("Vehicle_Stop"));
                    data.add(datanum);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return data;
    }
    public Bitmap GetBitmap(int VehicleNo){
        Bitmap Image=null;
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                String query = "SELECT VehicleImage FROM Vehicle WHERE Vehicle_Id=?";
                PreparedStatement pstmt = connection.prepareStatement(query);
                pstmt.setInt(1, VehicleNo);
                ResultSet resultSet = pstmt.executeQuery();
                if(resultSet.next()){
                    byte[] imageBytes=resultSet.getBytes("VehicleImage");
                    if(imageBytes != null && imageBytes.length > 0){
                        Image= BitmapFactory.decodeByteArray(imageBytes,0,imageBytes.length);
                    }
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }
        return Image;
    }
    public List<Map<String,String>>  selectLLicenseData(int key) {
        List<Map<String, String>> data = new ArrayList<Map<String, String>>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                String query = "SELECT LicenseOwnerName,Gender,ProvinceName,Address,Phone,Vehicle_Id,LicenseOwnerBirthDate,LicenseReleasingDate,LicenseRefreshDate,DriverLicenseType,LicenseValidityType,RefrshDrawings FROM DriverLicenses1,DriverLicense,Gender,Vehicle,Province WHERE DriverLicense.DriverLicense_Id=DriverLicenses1.License_Id AND DriverLicenses1.Gender_Id=Gender.Gender_Id AND DriverLicenses1.DriverLicense_Id=Vehicle.License_Id AND DriverLicenses1.Province_Id=Province.Province_Id AND DriverLicenses1.DriverLicense_Id=?";
                PreparedStatement pstmt = connection.prepareStatement(query);
                pstmt.setInt(1, key);
                ResultSet resultSet = pstmt.executeQuery();
                while (resultSet.next()){
                    Map<String,String> datanum=new HashMap<String,String>();
                    datanum.put("LicenseOwnerName",resultSet.getString("LicenseOwnerName"));
                    datanum.put("Gender",resultSet.getString("Gender"));
                    datanum.put("ProvinceName",resultSet.getString("ProvinceName"));
                    datanum.put("Address",resultSet.getString("Address"));
                    datanum.put("Phone",resultSet.getString("Phone"));
                    datanum.put("Vehicle_Id",resultSet.getString("Vehicle_Id"));
                    datanum.put("LicenseOwnerBirthDate",resultSet.getString("LicenseOwnerBirthDate"));
                    datanum.put("LicenseReleasingDate",resultSet.getString("LicenseReleasingDate"));
                    datanum.put("LicenseRefreshDate",resultSet.getString("LicenseRefreshDate"));
                    datanum.put("DriverLicenseType",resultSet.getString("DriverLicenseType"));
                    datanum.put("LicenseValidityType",resultSet.getString("LicenseValidityType"));
                    datanum.put("RefrshDrawings",resultSet.getString("RefrshDrawings"));
                    data.add(datanum);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }
        return data;

    }
    public List<Map<String,String>> selectCheckUpData(int key) {
        List<Map<String, String>> data = new ArrayList<Map<String, String>>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                String query = "SELECT Vehicle_Id,CheckupType FROM Checkup,CheckupType WHERE Checkup.CheckupType_Id=CheckupType.CheckupType_Id AND Checkup.Vehicle_Id=?";
                PreparedStatement pstmt = connection.prepareStatement(query);
                pstmt.setInt(1, key);
                ResultSet resultSet = pstmt.executeQuery();
                while (resultSet.next()){
                    Map<String,String> datanum=new HashMap<String,String>();
                    datanum.put("Vehicle_Id",resultSet.getString("Vehicle_Id"));
                    datanum.put("CheckupType",resultSet.getString("CheckupType"));
                    data.add(datanum);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return data;
    }

    public ArrayList selectVehicleID() {
        ArrayList<String>data=new ArrayList<String>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT Vehicle_Id FROM Vehicle");
                while (resultSet.next()){
                    String Vehicle_Id=resultSet.getString("Vehicle_Id");
                    data.add(Vehicle_Id);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }
        return data;

    }

    public ArrayList selectViolationType() {
        ArrayList<String>data=new ArrayList<String>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT Violation FROM Violation");
                while (resultSet.next()){
                    String Violation=resultSet.getString("Violation");
                    data.add(Violation);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return data;

    }
    public ArrayList selectProvinceId( ) {
        ArrayList<String>data=new ArrayList<String>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT ProvinceName FROM Province");
                while (resultSet.next()){
                    String ProvinceName=resultSet.getString("ProvinceName");
                    data.add(ProvinceName);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }


        return data;
    }

    public ArrayList AccidentType() {
        ArrayList<String>data=new ArrayList<String>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT AccidentType FROM AccidentType");
                while (resultSet.next()){
                    String AccidentType=resultSet.getString("AccidentType");
                    data.add(AccidentType);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return  data;

    }

    public ArrayList selectLicenceId() {
        ArrayList<String>data=new ArrayList<String>();

        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT DriverLicense_Id FROM DriverLicenses1");
                while (resultSet.next()){
                    String DriverLicense_Id=resultSet.getString("DriverLicense_Id");
                    data.add(DriverLicense_Id);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }


        return data;
    }

    public ArrayList selectCheckupVehicle() {
        ArrayList<String>data=new ArrayList<String>();
        try {
            Class.forName(CLASS);
            connection= DriverManager.getConnection(url,username,password);

            if(connection!=null){
                Statement statement=connection.createStatement();
                ResultSet resultSet=statement.executeQuery("SELECT DISTINCT Vehicle_Id FROM Checkup");
                while (resultSet.next()){
                    String Vehicle_Id=resultSet.getString("Vehicle_Id");
                    data.add(Vehicle_Id);
                }
            }
        } catch (ClassNotFoundException e) {
            e.printStackTrace();
        } catch (SQLException throwables) {
            throwables.printStackTrace();
        } finally {
            closeConnection();
        }

        return data;
    }

    private void closeConnection() {
        if (connection != null) {
            try {
                connection.close();
            } catch (SQLException e) {
                e.printStackTrace();
            }
        }
    }

}