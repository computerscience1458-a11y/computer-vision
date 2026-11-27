package com.example.the_passingsystem;

import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.app.AppCompatDelegate;
import androidx.core.app.ActivityCompat;

import android.Manifest;
import android.content.pm.PackageManager;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.Bundle;
import android.os.StrictMode;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.AutoCompleteTextView;
import android.widget.Button;
import android.widget.ImageView;
import android.widget.ListView;
import android.widget.SimpleAdapter;
import android.widget.Spinner;
import android.widget.TextView;

import com.example.dbdetails.CDB;

import java.util.ArrayList;
import java.util.Base64;
import java.util.List;
import java.util.Map;

import static java.lang.Integer.parseInt;

public class ActVehicleData extends AppCompatActivity {
    CDB db=new CDB();
    ListView VehicleData;
    Button btnOk,btnCancel;
    SimpleAdapter ADAhere;
    ImageView imageView;
    TextView txt;

    int VNum;
    AutoCompleteTextView spVNum2;
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_act_vehicle_data);

        ActivityCompat.requestPermissions(this,new String[]{Manifest.permission.INTERNET}, PackageManager.PERMISSION_GRANTED);
        StrictMode.ThreadPolicy policy=new StrictMode.ThreadPolicy.Builder().permitAll().build();
        StrictMode.setThreadPolicy(policy);




        VehicleData=(ListView) findViewById(R.id.VehicleData);
        spVNum2=(AutoCompleteTextView) findViewById(R.id.AtxtVNum);
        btnOk=(Button)findViewById(R.id.btnOk5);
        btnCancel=(Button)findViewById(R.id.btnCancel4);
        txt=(TextView)findViewById(R.id.textView14);
        spVNum2.setThreshold(1);

        ArrayAdapter array=new ArrayAdapter (this, android.R.layout.simple_list_item_1,db.selectVehicleID());

        spVNum2.setAdapter(array);
        spVNum2.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                spVNum2.showDropDown();

            }
        });
      /*  imageView.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                spVNum2.showDropDown();
            }
        });
*/
        btnCancel.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                finish();
            }
        });
btnOk.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View view) {
                List<Map<String,String>> MyData = null;
                VNum=parseInt(spVNum2.getText().toString());

                MyData= db.selectVehicleData(VNum);

                String[] fromwhere = { "Type","ManufactureType","Name","PaintingType","Color","PassableLicenseType","ReleasingPassableLicense","RefreshPassableLicense","LicenseValidityType","OwnerName","DriverLicense_Id","ProvinceName","Vehicle_Stop" };
                int[] viewswhere = { R.id.lblType,R.id.lblManufactureType,R.id.lblName,R.id.lblPaintingType,R.id.lblColor,R.id.lblPassableLicenseType,R.id.lblReleasePassableLicense,R.id.lblRefreshPassableLicense,R.id.lblLicenseValidityType2,R.id.lblOwnerName,R.id.lblDriverLicense_Id,R.id.lblProvince_Id,R.id.lblVehicleStop};
                ADAhere = new SimpleAdapter(ActVehicleData.this, MyData,R.layout.reportlayout, fromwhere, viewswhere);
                spVNum2.setVisibility(View.GONE);
                txt.setVisibility(View.GONE);
                btnOk.setVisibility(View.GONE);
                btnCancel.setVisibility(View.GONE);
                VehicleData.setAdapter(ADAhere);
                imageView=(ImageView)findViewById(R.id.vehicleimage);
                imageView.setVisibility(View.VISIBLE);
                imageView.setImageBitmap(db.GetBitmap(VNum));



            }
        });



    }


}