package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.app.AppCompatDelegate;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.app.DatePickerDialog;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.DatePicker;
import android.widget.EditText;
import android.widget.Spinner;
import android.widget.Toast;

import com.example.dbdetails.CDB;

import java.util.Calendar;

import static java.lang.Integer.parseInt;

public class ActViolation2 extends AppCompatActivity {

    CDB db=new CDB();
    private AutoCompleteTextView ViolationId,VehicleId,ProvinceId;
    private EditText ViolationPlace;

    @Override
    protected void onCreate(Bundle savedInstanceState) {

        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_violation2);

        final Calendar c =Calendar.getInstance();
        final int year=c.get(Calendar.YEAR);
        final int month=c.get(Calendar.MONTH);
        final int day=c.get(Calendar.DAY_OF_MONTH);
        final EditText txtdate=(EditText)findViewById(R.id.editTextDate);
        Button btn1=(Button)findViewById(R.id.btnCancel);
        btn1.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);



        VehicleId=(AutoCompleteTextView) findViewById(R.id.AtxtVnum);
        ViolationId=(AutoCompleteTextView) findViewById(R.id.AtxtVtype);
        ViolationPlace=(EditText)findViewById(R.id.etVPlace);
        ProvinceId=(AutoCompleteTextView) findViewById(R.id.AtxtPNum);
        ViolationId.setThreshold(1);
        VehicleId.setThreshold(1);
        ProvinceId.setThreshold(1);


        ArrayAdapter array=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectVehicleID());

        VehicleId.setAdapter(array);

        ArrayAdapter array1=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectViolationType());

        ViolationId.setAdapter(array1);
        ArrayAdapter array2=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectProvinceId());

        ProvinceId.setAdapter(array2);

        Button btnOk=(Button)findViewById(R.id.btnOk);

        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {

                int VeId=parseInt(VehicleId.getText().toString());
                String VPr=ProvinceId.getText().toString(), ViId=ViolationId.getText().toString();
                String  VDT=txtdate.getText().toString(),VP=ViolationPlace.getText().toString();

                if(VeId==0||ViId.trim().equals("")||VDT.trim().equals("")||VP.trim().equals("")||VPr.trim().equals("")){
                    Toast.makeText(ActViolation2.this, "يجب عليك ادخال جميع البيانات بشكل صحيح", Toast.LENGTH_SHORT).show();
                }
               else {
                    boolean resulte=db.InsertViolation(VeId,ViId,VDT,VP,VPr);
                    if(resulte==true)
                        Toast.makeText(ActViolation2.this,"تم الاضافة",Toast.LENGTH_SHORT).show();
                    else
                        Toast.makeText(ActViolation2.this,"Error",Toast.LENGTH_SHORT).show();

                }
            }
        });

        txtdate.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                DatePickerDialog datePicker=new DatePickerDialog(ActViolation2.this, new DatePickerDialog.OnDateSetListener() {
                    @Override
                    public void onDateSet(DatePicker datePicker, int year, int  monthOfYear, int dayOfMonth) {
                        monthOfYear+=1;
                        txtdate.setText(year+"-"+monthOfYear+"-"+dayOfMonth);
                    }
                },year,month,day);
                datePicker.setTitle("select date");
                datePicker.show();
            }
        });
    }
}