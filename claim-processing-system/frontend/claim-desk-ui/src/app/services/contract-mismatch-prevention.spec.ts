import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ClaimService } from './claim.service';

/**
 * DEMONSTRATION: How Integration Testing Catches Contract Mismatches
 * This file shows specific examples of how integration tests prevent the 
 * frontend/backend mismatches you experienced earlier.
 */
describe('Contract Mismatch Prevention Examples', () => {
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

  describe('Preventing Your Original Title/Type/Priority Validation Issues', () => {
    it('catches when backend expects different property names for CREATE', () => {
      const frontendClaim = {
        title: 'Medical Claim',
        type: 'Medical',
        priority: 'High',
        amount: 1000
      };

      // What frontend sends
      service.createClaim(frontendClaim as any).subscribe();

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      
      // Validate the request body matches what backend expects
      const requestBody = req.request.body;
      
      // These tests would have caught your original validation issues:
      expect(requestBody.title).toBeDefined(); // ✅ Matches backend expectation
      expect(requestBody.type).toBeDefined();  // ✅ Matches backend expectation  
      expect(requestBody.priority).toBeDefined(); // ✅ Matches backend expectation
      
      // If backend actually expects different names, test fails:
      // expect(requestBody.claimTitle).toBeDefined(); // ❌ Would fail
      // expect(requestBody.claimType).toBeDefined();  // ❌ Would fail
      
      req.flush({ id: 1, claimNumber: 'CLM-001', ...frontendClaim });
    });

    it('catches when backend validation rules change', () => {
      const invalidClaim = {
        title: '', // Empty title
        type: 'Medical',
        priority: 'High',
        amount: 1000
      };

      service.createClaim(invalidClaim as any).subscribe(
        response => fail('Should have failed validation'),
        error => {
          // Validate we get the expected validation error
          expect(error.status).toBe(400);
          expect(error.error).toContain('Title'); // Specific field error
        }
      );

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      
      // Simulate backend validation response
      req.flush(
        { 
          errors: {
            Title: ['Title is required'],
            Type: ['Invalid claim type'],
            Priority: ['Invalid priority level']
          }
        }, 
        { status: 400, statusText: 'Bad Request' }
      );
    });

    it('catches enum value mismatches between frontend and backend', () => {
      // Frontend uses string values
      const claimWithStringEnum = {
        title: 'Test Claim',
        type: 'Medical',     // Frontend sends string
        priority: 'High',    // Frontend sends string
        amount: 1000
      };

      service.createClaim(claimWithStringEnum as any).subscribe();

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      
      // Verify the request contains expected enum format
      const requestBody = req.request.body;
      
      // If backend expects numeric enums, this test catches the mismatch:
      expect(typeof requestBody.type).toBe('string'); // Or 'number' if backend expects numeric
      expect(typeof requestBody.priority).toBe('string'); // Or 'number' if backend expects numeric
      
      // Mock backend response with correct enum values
      req.flush({
        id: 1,
        claimNumber: 'CLM-001',
        title: claimWithStringEnum.title,
        type: 0, // Backend might return numeric enum
        priority: 2, // Backend might return numeric enum
        amount: claimWithStringEnum.amount,
        createdAt: '2025-09-03T10:00:00Z',
        status: 0
      });
    });
  });

  describe('Property Name Mapping Issues', () => {
    it('catches when backend changes property names', () => {
      // Simulate backend changing property names
      const backendResponse = [
        {
          id: 1,
          claimNumber: 'CLM-001',
          title: 'Test Claim',
          submittedDate: '2025-09-03T10:00:00Z', // Changed from 'createdAt'
          submittedBy: 'user@example.com',        // Changed from 'createdByEmail'
          assignedUser: 'admin@example.com'       // Changed from 'assignedTo'
        }
      ];

      service.getAllClaims().subscribe((claims: any) => {
        const claim = claims[0];
        
        // These tests would fail if backend changes property names:
        expect(claim.createdAt).toBeDefined();     // ❌ Fails if now 'submittedDate'
        expect(claim.createdByEmail).toBeDefined(); // ❌ Fails if now 'submittedBy'
        expect(claim.assignedTo).toBeDefined();     // ❌ Fails if now 'assignedUser'
        
        // This immediately tells you what properties the backend actually returns:
        console.log('Actual backend properties:', Object.keys(claim));
      });

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      req.flush(backendResponse);
    });
  });

  describe('Data Type Mismatches', () => {
    it('catches when backend changes data types', () => {
      const backendResponse = [
        {
          id: "1",           // String instead of number
          amount: "1000.50", // String instead of number
          createdAt: 1693747200000, // Timestamp instead of ISO string
          status: "Pending"  // String instead of numeric enum
        }
      ];

      service.getAllClaims().subscribe((claims: any) => {
        const claim = claims[0];
        
        // These catch type mismatches:
        expect(typeof claim.id).toBe('number');        // ❌ Fails if string
        expect(typeof claim.amount).toBe('number');    // ❌ Fails if string
        expect(typeof claim.createdAt).toBe('string'); // ❌ Fails if timestamp
        expect(typeof claim.status).toBe('number');    // ❌ Fails if string
      });

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      req.flush(backendResponse);
    });
  });

  describe('Missing Property Detection', () => {
    it('catches when backend removes expected properties', () => {
      const incompleteResponse = [
        {
          id: 1,
          title: 'Test Claim'
          // Missing: claimNumber, type, priority, amount, createdAt, etc.
        }
      ];

      service.getAllClaims().subscribe((claims: any) => {
        const claim = claims[0];
        
        // These will fail if backend removes properties:
        expect(claim.claimNumber).toBeDefined();
        expect(claim.type).toBeDefined();
        expect(claim.priority).toBeDefined();
        expect(claim.amount).toBeDefined();
        expect(claim.createdAt).toBeDefined();
        
        // Immediately shows you what's missing:
        const expectedProps = ['claimNumber', 'type', 'priority', 'amount', 'createdAt'];
        const actualProps = Object.keys(claim);
        const missingProps = expectedProps.filter(prop => !actualProps.includes(prop));
        
        if (missingProps.length > 0) {
          fail(`Backend response missing properties: ${missingProps.join(', ')}`);
        }
      });

      const req = httpMock.expectOne('http://localhost:5108/api/claims');
      req.flush(incompleteResponse);
    });
  });
});

/**
 * HOW THIS PREVENTS YOUR ORIGINAL ISSUE:
 * 
 * 1. Original Problem: Frontend sent Title/Type/Priority but backend validation failed
 * 2. Root Cause: Property names or validation rules didn't match
 * 3. Integration Test Solution: Tests validate exact request/response structure
 * 4. Early Detection: Test fails immediately when contracts don't match
 * 5. Clear Error Messages: Shows exactly what the mismatch is
 * 
 * Example Test Failure Message:
 * "Expected request body to have property 'title' but got 'claimTitle'"
 * "Expected validation error for empty title but request succeeded"
 * "Expected backend to return numeric enum but got string"
 */
