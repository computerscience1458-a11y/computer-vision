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

public class ActCheckUp extends AppCompatActivity {
    CDB db=new CDB();
    AutoCompleteTextView spVnum;
    ListView CheckUpData;
    Button btnOk,btnCancel;
    SimpleAdapter ADAhere;
    TextView txt;
    int VNum;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_check_up);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);

        spVnum=(AutoCompleteTextView) findViewById(R.id.AtxrVnum1);
        CheckUpData=(ListView) findViewById(R.id.CheckUpData);
        btnOk=(Button)findViewById(R.id.btnOk7);
        btnCancel=(Button)findViewById(R.id.btnCancel6);
        txt=(TextView)findViewById(R.id.textView15);
        spVnum.setThreshold(1);

        ArrayAdapter array=new ArrayAdapter(this, android.R.layout.simple_list_item_1,db.selectCheckupVehicle());

        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });
        spVnum.setAdapter(array);
        btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                List<Map<String,String>> MyData = null;
                VNum=parseInt(spVnum.getText().toString());

                MyData= db.selectCheckUpData(VNum);
                String[] fromwhere = { "Vehicle_Id","CheckupType" };
                int[] viewswhere = {R.id.lblVehicle1, R.id.lblCheckUp};
                ADAhere = new SimpleAdapter(ActCheckUp.this, MyData,R.layout.reportlayer2, fromwhere, viewswhere);
                spVnum.setVisibility(View.GONE);
                txt.setVisibility(View.GONE);
                btnOk.setVisibility(View.GONE);
                btnCancel.setVisibility(View.GONE);
                CheckUpData.setAdapter(ADAhere);
            }
        });
    }
}