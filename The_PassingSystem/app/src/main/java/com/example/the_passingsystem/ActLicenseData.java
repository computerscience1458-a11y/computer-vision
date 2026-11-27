package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.content.pm.PackageManager;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.ListView;
import android.widget.SimpleAdapter;
import android.widget.Spinner;
import android.widget.TextView;

import com.example.dbdetails.CDB;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

import static java.lang.Integer.parseInt;

public class ActLicenseData extends AppCompatActivity {
    CDB db=new CDB();
    ListView LicenseData;
    AutoCompleteTextView spLicence;
    Button btnOk,btnCancel;
    SimpleAdapter ADAhere;
    TextView txt;

    int VNum;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_license_data);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);

        LicenseData=(ListView) findViewById(R.id.LicenseData);
        spLicence=(AutoCompleteTextView) findViewById(R.id.AtxtLicNum);
        btnOk=(Button)findViewById(R.id.btnOk6);
        btnCancel=(Button)findViewById(R.id.btnCancel5);
        txt=(TextView)findViewById(R.id.textView20);
        spLicence.setThreshold(1);

        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });

        ArrayAdapter array=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectLicenceId());

        spLicence.setAdapter(array);
        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                List<Map<String,String>> MyData = null;
                VNum=parseInt(spLicence.getText().toString());

                MyData= db.selectLLicenseData(VNum);
                String[] fromwhere = { "LicenseOwnerName","Gender","ProvinceName","Address","Phone","Vehicle_Id","LicenseOwnerBirthDate","LicenseReleasingDate","LicenseRefreshDate","DriverLicenseType","LicenseValidityType","RefrshDrawings"};
                int[] viewswhere = {R.id.lblLicenseOwnerName, R.id.lblGender,R.id.lblProvinceName1,R.id.lblAddress1,R.id.lblPhone1,R.id.lblVehicle_Id1,R.id.lblLicenseOwnerBirthDate1,R.id.lblLicenseReleasingDate1,R.id.lblLicenseRefreshDate1,R.id.lblDriverLicenseType1,R.id.lblLicenseValidityType1,R.id.lblRefrshDrawings};
                ADAhere = new SimpleAdapter(ActLicenseData.this, MyData,R.layout.reportlayer1, fromwhere, viewswhere);
                spLicence.setVisibility(View.GONE);
                txt.setVisibility(View.GONE);
                btnOk.setVisibility(View.GONE);
                btnCancel.setVisibility(View.GONE);
                LicenseData.setAdapter(ADAhere);
            }
        });

    }
}