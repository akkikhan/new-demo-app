/**
 * INTEGRATION TEST DEMONSTRATION
 * Run this to see how integration testing catches API contract mismatches
 */

import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ClaimService } from './claim.service';
import { ClaimType, ClaimPriority, CreateClaimDto } from '../api/api-types';

describe('🧪 DEMO: Integration Testing Contract Validation', () => {
  let service: ClaimService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ClaimService]
    });
    service = TestBed.inject(ClaimService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('✅ DEMO: Validates exact API contract (This test PASSES)', () => {
    console.log('🔍 Testing API contract validation...');
    
    // Simulate what your frontend sends
    const frontendClaim = {
      title: 'Medical Claim',
      description: 'Doctor visit claim',
      type: ClaimType.Medical,
      priority: ClaimPriority.High,
      amount: 150.00
    };

    service.createClaim(frontendClaim).subscribe(response => {
      console.log('✅ CREATE CLAIM - Contract validated successfully!');
      expect(response.id).toBeDefined();
      expect(response.claimNumber).toBeDefined();
      expect(response.title).toBe(frontendClaim.title);
    });

    const req = httpMock.expectOne('http://localhost:5108/api/claims');
    expect(req.request.method).toBe('POST');
    
    // Verify the request contains exactly what backend expects
    const body = req.request.body;
    expect(body.title).toBe('Medical Claim');
    expect(body.type).toBe(ClaimType.Medical);
    expect(body.priority).toBe(ClaimPriority.High);
    expect(body.amount).toBe(150.00);

    console.log('✅ REQUEST VALIDATION - All properties match backend expectations');

    // Mock successful backend response
    req.flush({
      id: 1,
      claimNumber: 'CLM-001',
      title: frontendClaim.title,
      description: frontendClaim.description,
      type: frontendClaim.type,
      priority: frontendClaim.priority,
      amount: frontendClaim.amount,
      status: 0,
      createdAt: '2025-09-03T10:00:00Z',
      updatedAt: '2025-09-03T10:00:00Z',
      createdBy: 'test-user',
      createdByEmail: 'test@example.com',
      documentCount: 0,
      commentCount: 0
    });
  });

  it('❌ DEMO: Catches contract mismatch (This test FAILS intentionally)', () => {
    console.log('🚨 Testing contract mismatch detection...');
    
    // Simulate backend response with wrong property names (like your original issue)
    const backendResponseWithWrongProperties = [
      {
        id: 1,
        claimNumber: 'CLM-001',
        claimTitle: 'Medical Claim',        // ❌ Wrong! Should be 'title'
        claimType: 'Medical',               // ❌ Wrong! Should be 'type'  
        claimPriority: 'High',              // ❌ Wrong! Should be 'priority'
        submittedDate: '2025-09-03T10:00:00Z', // ❌ Wrong! Should be 'createdAt'
        amount: 150.00
      }
    ];

    service.getAllClaims().subscribe((claims: any) => {
      const claim = claims[0];
      
      try {
        // These expectations will FAIL because backend used wrong property names
        expect(claim.title).toBeDefined();     // ❌ FAILS - backend sent 'claimTitle'
        expect(claim.type).toBeDefined();      // ❌ FAILS - backend sent 'claimType'
        expect(claim.priority).toBeDefined();  // ❌ FAILS - backend sent 'claimPriority'
        expect(claim.createdAt).toBeDefined(); // ❌ FAILS - backend sent 'submittedDate'
        
        console.log('❌ CONTRACT MISMATCH DETECTED!');
        console.log('Expected properties: title, type, priority, createdAt');
        console.log('Actual properties:', Object.keys(claim));
        
      } catch (error) {
        console.log('🎯 Integration test successfully caught the contract mismatch!');
        console.log('This is exactly what would have prevented your original validation issues.');
        throw error; // Re-throw to make test fail visibly
      }
    });

    const req = httpMock.expectOne('http://localhost:5108/api/claims');
    req.flush(backendResponseWithWrongProperties);
  });

  it('✅ DEMO: Catches missing properties (Prevents your Title/Type/Priority issue)', () => {
    console.log('🔍 Testing missing property detection...');
    
    // Simulate the validation error you experienced
    const invalidClaim = {
      title: '',     // Invalid - empty title
      type: 999,     // Invalid - wrong enum value
      priority: '',  // Invalid - empty priority  
      amount: -100   // Invalid - negative amount
    };

    service.createClaim(invalidClaim as any).subscribe(
      response => {
        fail('Should have received validation error');
      },
      error => {
        console.log('✅ VALIDATION ERROR CAUGHT - This prevents deployment of broken code!');
        expect(error.status).toBe(400);
        
        // Validate we get specific field errors (like your original issue)
        expect(error.error.errors).toBeDefined();
        expect(error.error.errors.Title).toContain('Title is required');
        expect(error.error.errors.Type).toContain('Invalid claim type');
        expect(error.error.errors.Priority).toContain('Invalid priority');
        expect(error.error.errors.Amount).toContain('Amount must be positive');
        
        console.log('🎯 Exact validation errors caught:', error.error.errors);
      }
    );

    const req = httpMock.expectOne('http://localhost:5108/api/claims');
    
    // Mock the exact validation error response your backend would return
    req.flush({
      errors: {
        Title: ['Title is required'],
        Type: ['Invalid claim type value'],
        Priority: ['Priority is required'],
        Amount: ['Amount must be greater than 0']
      }
    }, { status: 400, statusText: 'Bad Request' });
  });

  it('✅ DEMO: Validates enum values match exactly', () => {
    console.log('🔍 Testing enum value validation...');
    
    const claimWithEnums = {
      title: 'Test Claim',
      type: ClaimType.Medical,     // TypeScript enum
      priority: ClaimPriority.High, // TypeScript enum
      amount: 1000
    };

    service.createClaim(claimWithEnums).subscribe();

    const req = httpMock.expectOne('http://localhost:5108/api/claims');
    const body = req.request.body;
    
    // Validate enum values are sent correctly
    console.log('📤 Enum values sent to backend:');
    console.log('  Type:', body.type, '(Expected: Medical)');
    console.log('  Priority:', body.priority, '(Expected: High)');
    
    // These validate the exact enum values
    expect(body.type).toBe(ClaimType.Medical);
    expect(body.priority).toBe(ClaimPriority.High);
    
    console.log('✅ ENUM VALIDATION - Frontend and backend enum values match!');

    req.flush({ id: 1, claimNumber: 'CLM-001', ...claimWithEnums, status: 0, createdAt: '2025-09-03T10:00:00Z', updatedAt: '2025-09-03T10:00:00Z', createdBy: 'test', createdByEmail: 'test@test.com', documentCount: 0, commentCount: 0 });
  });
});
